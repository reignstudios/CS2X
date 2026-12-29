# Writes CS2X\Vectors.cs, CS2X\Matrices.cs, CS2X\Intrinsics.cs and CS2X\Textures.cs of
# CS2X.CoreLib.Shaders, the folder of source that CS2X.CoreLib.HLSL, CS2X.CoreLib.GLSL and
# CS2X.CoreLib.Metal all compile.
#
# The vector types, the matrix types and the functions of a shader are the same few shapes many
# times over (a vector of four has 336 swizzles), so they are written by this script and not by
# hand. It is not part of the build: change it, run it (powershell -File Generate.ps1), and commit
# the files.
#
# A type or a function has one name and one meaning in C# (Float4, Float4x4, Lerp, Mul), so that
# the source of a shader is the same for every shader language. What differs is what each is in
# HLSL, in GLSL and in the Metal Shading Language (MSL), and its attributes say that side by side:
# [Hlsl("lerp"), Glsl("mix"), Msl("mix")], or [Native("abs")] where the three have one text for it.
# What a language says of its versions stands beside it: [ShaderModel], [PixelShaderModel] and
# [VertexShaderModel] for HLSL, [GlslVersion], [GlslBefore] and [GlslExtension] for GLSL,
# [MetalVersion] for MSL (CS2X\Attributes.cs has what each means). A build reads the attributes of
# its own language and passes the others over.
#
# Every member is written twice. Under "#if CS2X_SHADER" it is the declaration CS2X reads: extern,
# with what it is in each language, since the compiler of the language has the body. Under "#else"
# it is the same member with a C# body, for a build of these files with real .NET, where a shader
# can then be run and debugged on the CPU. The three core library projects define CS2X_SHADER, so
# CS2X never sees the bodies. A member one language does not have at all is inside
# "#if !CS2X_GLSL" (the functions of 64-bit integers).
#
# With -ProbeFile <file> the script also writes a source of MSL with one function for every text
# the library has for MSL, each with arguments of the types of its member. Apple's compiler reads
# it ("xcrun metal -c"), so that every text is held to the compiler and not to memory. The file is
# no part of the library.

param([string]$ProbeFile)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$encoding = New-Object Text.UTF8Encoding($false)

# Model is the first version of HLSL that has the kind, where the oldest one does not.
$kinds = @(
    @{ Name = 'Float'; Cs = 'float'; Hlsl = 'float'; Glsl = 'vec'; Msl = 'float'; Model = $null; One = '1f'; Zero = '0f'; MslOne = '1.0f'; MslZero = '0.0f' },
    @{ Name = 'Int'; Cs = 'int'; Hlsl = 'int'; Glsl = 'ivec'; Msl = 'int'; Model = $null; One = '1'; Zero = '0'; MslOne = '1'; MslZero = '0' },
    @{ Name = 'UInt'; Cs = 'uint'; Hlsl = 'uint'; Glsl = 'uvec'; Msl = 'uint'; Model = '4, 0'; One = '1u'; Zero = '0u'; MslOne = '1u'; MslZero = '0u' },
    @{ Name = 'Bool'; Cs = 'bool'; Hlsl = 'bool'; Glsl = 'bvec'; Msl = 'bool'; Model = $null; One = 'true'; Zero = 'false'; MslOne = 'true'; MslZero = 'false' }
)
$components = 'X', 'Y', 'Z', 'W'

function Header {
    return @(
        '// Written by Generate.ps1. Do not edit: change the script and run it.',
        '//',
        '// CS2X_SHADER is defined by every shader core library project (CS2X.CoreLib.HLSL, CS2X.CoreLib.GLSL,',
        '// CS2X.CoreLib.Metal), which all compile this file: the members are then extern and stand for',
        '// what the shader language of the build has, which their attributes say for each language.',
        '// Without it (a build with real .NET, to run a shader on the CPU) the same members have C# bodies.',
        '',
        'using System;',
        '',
        '#pragma warning disable CS0660, CS0661 // == and != without Equals: these types compare component by component',
        '',
        'namespace CS2X',
        '{'
    )
}

function Save([string]$name, [Collections.Generic.List[string]]$lines) {
    $lines.Add('}')
    [IO.File]::WriteAllText((Join-Path $here "CS2X\$name"), (($lines -join "`r`n") + "`r`n"), $encoding)
}

# ---- What a language says of its versions -----------------------------------------------------

# HLSL: the first version that has something, where the oldest one this library is for does not.
function Model([string]$model) {
    if ($model) { return "ShaderModel($model)" }
    return ''
}

# GLSL: the first versions that have something: "400, 310" is GLSL 4.00 and GLSL ES 3.10, and 0 a
# language without it.
function GlslSince([string]$version) {
    if ($version) { return "GlslVersion($version)" }
    return ''
}

# GLSL: what something is in the versions before the ones named, where it is written another way
# there (CS2X.GlslBeforeAttribute): "130, 300" and a text are what GLSL before 1.30 and GLSL ES
# before 3.00 have for it.
function GlslBefore([string]$version, [string]$native) {
    if ($version) { return "GlslBefore($version, `"$native`")" }
    return ''
}

# MSL: the first version that has something: "2, 1" is MSL 2.1.
function MslSince([string]$version) {
    if ($version) { return "MetalVersion($version)" }
    return ''
}

# GLSL: the first versions with unsigned integers, operators on the bits of an integer, and the
# functions that came with them (trunc, round, isnan, the functions of integers).
$bitsVersion = '130, 300'

# GLSL: the functions an extension of the target gives to versions that do not have them
# (CS2X.GlslExtensionAttribute): the slopes, which GLSL ES 1.00 has by GL_OES_standard_derivatives.
$byExtension = @{ Ddx = 'gles-derivatives'; Ddy = 'gles-derivatives'; Fwidth = 'gles-derivatives' }

# MSL: the first version with integers of 64 bits a shader can compute with, and the first with
# the function that turns the bits of an integer around.
$longVersion = '2, 3'
$reverseVersion = '2, 1'

# The GLSL type of a type of this library: "vec3" for Float3, "float" for float.
function GlslType([string]$type) {
    if ($type -match '^Float([234])x([234])$') {
        if ($Matches[1] -eq $Matches[2]) { return "mat$($Matches[1])" }
        return "mat$($Matches[1])x$($Matches[2])"
    }
    if ($type -match '^Float([234])$') { return "vec$($Matches[1])" }
    if ($type -match '^Int([234])$') { return "ivec$($Matches[1])" }
    if ($type -match '^UInt([234])$') { return "uvec$($Matches[1])" }
    if ($type -match '^Bool([234])$') { return "bvec$($Matches[1])" }
    return $type
}

# The MSL type of a type of this library: "float3" for Float3, "float" for float. A matrix of
# three rows of four numbers, Float3x4, is "float4x3": MSL names the columns first.
function MslType([string]$type) {
    if ($type -match '^Float([234])x([234])$') { return "float$($Matches[2])x$($Matches[1])" }
    if ($type -match '^Float([234])$') { return "float$($Matches[1])" }
    if ($type -match '^Int([234])$') { return "int$($Matches[1])" }
    if ($type -match '^UInt([234])$') { return "uint$($Matches[1])" }
    if ($type -match '^Bool([234])$') { return "bool$($Matches[1])" }
    if ($type -eq 'SamplerState') { return 'sampler' }
    return $type
}

# ---- The attributes of a declaration ------------------------------------------------------------

# What something is in HLSL, in GLSL and in MSL, in that order: one text is the same in all three,
# and a text that is null is a language that does not have it.
function Three($native) {
    if ($native -is [array]) { return , $native }
    return , @($native, $native, $native)
}

# The attributes of one declaration, without the brackets: what it is in each language ([Native]
# where the three agree), and then what each language says of its versions.
function Attributes($native, [string]$hlslMore, [string]$glslMore, [string]$mslMore) {
    $names = Three $native
    $parts = @()
    if ($null -ne $names[0] -and $null -ne $names[1] -and $null -ne $names[2] -and $names[0] -ceq $names[1] -and $names[1] -ceq $names[2]) {
        $parts += "Native(`"$($names[0])`")"
    }
    else {
        if ($null -ne $names[0]) { $parts += "Hlsl(`"$($names[0])`")" }
        if ($null -ne $names[1]) { $parts += "Glsl(`"$($names[1])`")" }
        if ($null -ne $names[2]) { $parts += "Msl(`"$($names[2])`")" }
    }
    foreach ($more in $hlslMore, $glslMore, $mslMore) { if ($more) { $parts += $more } }
    return $parts -join ', '
}

# ---- The probe ----------------------------------------------------------------------------------

$script:probeLines = New-Object 'Collections.Generic.List[string]'
$script:probeCount = 0

# One function of the probe: what a text of MSL is at a call with arguments of these types.
# $form is "function" (a name is called), "operator" (a symbol stands between or before its
# operands) or "index" (the text follows the first argument). $texture is the MSL type of the
# texture a method is called on.
function P([string]$return, [string]$native, [string]$parameters, [string]$form = 'function', [string]$version, [string]$texture) {
    if (-not $ProbeFile) { return }
    $script:probeCount++
    $declared = @()
    $names = @()
    if ($texture) { $declared += "$texture t" }
    $index = 0
    foreach ($parameter in $parameters.Split(',')) {
        if (-not $parameter.Trim()) { continue }
        $words = $parameter.Trim().Split(' ')
        $index++
        $type = MslType $words[-2]
        $names += "x$index"
        if ($words[0] -eq 'out' -or $words[0] -eq 'ref') { $declared += "thread $type& x$index" } else { $declared += "$type x$index" }
    }
    $statements = $native.EndsWith(';')
    if ($native.Contains('$')) {
        $text = $native.Replace('$t', 't')
        for ($i = $names.Count; $i -ge 1; $i--) { $text = $text.Replace("`$$i", "x$i") }
    }
    elseif ($form -eq 'operator' -and $native -notmatch '^[A-Za-z0-9_]+$') {
        if ($names.Count -eq 1) { $text = "($native$($names[0]))" } else { $text = "($($names[0]) $native $($names[1]))" }
    }
    elseif ($form -eq 'index') {
        $text = "$($names[0])$native"
    }
    else {
        $text = "$native($($names -join ', '))"
    }
    $result = MslType $return
    if ($version) { $script:probeLines.Add("#if __METAL_VERSION__ >= $($version.Replace(', ', ''))0") }
    if ($statements -or $result -eq 'void') {
        $end = if ($statements) { '' } else { ';' }
        $script:probeLines.Add("static void probe_$($script:probeCount)($($declared -join ', ')) { $text$end }")
    }
    else {
        $script:probeLines.Add("static $result probe_$($script:probeCount)($($declared -join ', ')) { return $text; }")
    }
    if ($version) { $script:probeLines.Add('#endif') }
}

# ---- The two forms of a member --------------------------------------------------------------------

# The two forms of the members of one type: what CS2X reads, and the C# bodies.
$script:ext = $null
$script:cpu = $null
# Whether the declarations CS2X reads are inside "#if !CS2X_GLSL" just now.
$script:notGlsl = $false

function Both([string]$extern, [string]$body) {
    $script:ext.Add($extern)
    $script:cpu.Add($body)
}

function Gap {
    $script:ext.Add('')
    $script:cpu.Add('')
}

# A declaration CS2X reads, of something GLSL has ($true) or has not.
function Extern([string]$line, [bool]$inGlsl) {
    if (-not $inGlsl -and -not $script:notGlsl) { $script:ext.Add('#if !CS2X_GLSL') }
    if ($inGlsl -and $script:notGlsl) { $script:ext.Add('#endif') }
    $script:notGlsl = -not $inGlsl
    $script:ext.Add($line)
}

function Flush([Collections.Generic.List[string]]$lines) {
    if ($script:notGlsl) { $script:ext.Add('#endif') }
    $script:notGlsl = $false
    $lines.Add('#if CS2X_SHADER')
    foreach ($line in $script:ext) { $lines.Add($line) }
    $lines.Add('#else')
    foreach ($line in $script:cpu) { $lines.Add($line) }
    $lines.Add('#endif')
}

# "f(X), f(Y), f(Z)" for the components of a vector of a size.
function Each([int]$size, [scriptblock]$of, [string]$separator = ', ') {
    return (0..($size - 1) | ForEach-Object { & $of $components[$_] }) -join $separator
}

# An operator: both forms of the member, and its function of the probe. $native is what it is in
# each language (Three), -Hlsl and -Glsl what those languages say of their versions.
function Operator([string]$return, [string]$symbol, $native, [string]$parameters, [string]$body, [string]$Hlsl, [string]$Glsl) {
    $names = Three $native
    Both "        [$(Attributes $names $Hlsl $Glsl)] public static extern $return operator $symbol($parameters);" "        public static $return operator $symbol($parameters) { return $body; }"
    P $return $names[2] $parameters 'operator'
}

# ---- Vectors ---------------------------------------------------------------------------------

# A constructor from parts: each part is a number or a smaller vector.
function Constructor([string]$type, $native, [string]$scalar, [string]$kindName, [object[]]$parts) {
    $names = Three $native
    $parameters = @()
    $assignments = @()
    $at = 0
    foreach ($part in $parts) {
        $name = $part[0]
        $size = $part[1]
        if ($size -eq 1) {
            $parameters += "$scalar $name"
            $assignments += "$($components[$at]) = $name;"
            $at++
        }
        else {
            $parameters += "$kindName$size $name"
            foreach ($index in 0..($size - 1)) {
                $assignments += "$($components[$at]) = $name.$($components[$index]);"
                $at++
            }
        }
    }
    $list = $parameters -join ', '
    Both "        [$(Attributes $names)] public extern $type($list);" "        public $type($list) { $($assignments -join ' ') }"
    P $type $names[2] $list
}

function Convert($from, $to, [string]$component) {
    if ($to.Name -eq 'Bool') { return "value.$component != $($from.Zero)" }
    if ($from.Name -eq 'Bool') { return "value.$component ? $($to.One) : $($to.Zero)" }
    return "($($to.Cs))value.$component"
}

function Swizzles($kind, [int]$size) {
    foreach ($length in 2..4) {
        $count = [Math]::Pow($size, $length)
        for ($index = 0; $index -lt $count; $index++) {
            $name = ''
            $rest = $index
            $digits = @()
            for ($place = 0; $place -lt $length; $place++) {
                $digits = , ($rest % $size) + $digits
                $rest = [Math]::Floor($rest / $size)
            }
            foreach ($digit in $digits) { $name += $components[$digit] }
            $distinct = ($digits | Select-Object -Unique).Count -eq $length
            $result = "$($kind.Name)$length"
            $read = "new $result($(($digits | ForEach-Object { $components[$_] }) -join ', '))"
            if ($distinct) {
                $write = (0..($length - 1) | ForEach-Object { "$($components[$digits[$_]]) = value.$($components[$_]);" }) -join ' '
                Both "        [Native(`"$($name.ToLowerInvariant())`")] public extern $result $name { get; set; }" "        public $result $name { get { return $read; } set { $write } }"
            }
            else {
                Both "        [Native(`"$($name.ToLowerInvariant())`")] public extern $result $name { get; }" "        public $result $name { get { return $read; } }"
            }
        }
    }
}

$vectors = New-Object 'Collections.Generic.List[string]'
foreach ($line in (Header)) { $vectors.Add($line) }
$first = $true
foreach ($kind in $kinds) {
    foreach ($size in 2..4) {
        $type = "$($kind.Name)$size"
        $hlsl = "$($kind.Hlsl)$size"
        $glsl = "$($kind.Glsl)$size"
        $msl = "$($kind.Msl)$size"
        $scalar = $kind.Cs
        $name = $kind.Name
        if (-not $first) { $vectors.Add('') }
        $first = $false
        $vectors.Add("    /// <summary>$size values of the type ${scalar}: in HLSL and in MSL the type $hlsl, in GLSL $glsl.</summary>")
        # GLSL has unsigned integers from 1.30 on, and GLSL ES from 3.00 on.
        $vectors.Add("    [$(Attributes @($hlsl, $glsl, $msl) (Model $kind.Model) $(if ($name -eq 'UInt') { GlslSince $bitsVersion }))]")
        $vectors.Add("    public struct $type")
        $vectors.Add('    {')
        foreach ($component in $components[0..($size - 1)]) {
            $vectors.Add("        [Native(`"$($component.ToLowerInvariant())`")] public $scalar $component;")
        }
        $vectors.Add('')
        $script:ext = New-Object 'Collections.Generic.List[string]'
        $script:cpu = New-Object 'Collections.Generic.List[string]'

        $made = @($hlsl, $glsl, $msl)
        $each = @()
        foreach ($component in $components[0..($size - 1)]) { $each += , @($component.ToLowerInvariant(), 1) }
        Constructor $type $made $scalar $name $each
        Both "        /// <summary>Every component is the value.</summary>" "        /// <summary>Every component is the value.</summary>"
        # In HLSL a number is cast to the vector.
        Both "        [$(Attributes @("($hlsl)", $glsl, $msl))] public extern $type($scalar value);" "        public $type($scalar value) { $(Each $size { param($c) "$c = value;" } ' ') }"
        P $type $msl "$scalar value"
        if ($size -eq 3) {
            Constructor $type $made $scalar $name @(@('xy', 2), @('z', 1))
            Constructor $type $made $scalar $name @(@('x', 1), @('yz', 2))
        }
        if ($size -eq 4) {
            Constructor $type $made $scalar $name @(@('xyz', 3), @('w', 1))
            Constructor $type $made $scalar $name @(@('x', 1), @('yzw', 3))
            Constructor $type $made $scalar $name @(@('xy', 2), @('zw', 2))
            Constructor $type $made $scalar $name @(@('xy', 2), @('z', 1), @('w', 1))
            Constructor $type $made $scalar $name @(@('x', 1), @('yz', 2), @('w', 1))
            Constructor $type $made $scalar $name @(@('x', 1), @('y', 1), @('zw', 2))
        }
        Gap

        foreach ($other in $kinds) {
            if ($other.Name -eq $kind.Name) { continue }
            # HLSL: the struct already says so when it is this kind that needs the version.
            $model = if ($kind.Model) { $null } else { $other.Model }
            $from = "$($other.Name)$size"
            $values = (0..($size - 1) | ForEach-Object { Convert $other $kind $components[$_] }) -join ', '
            # A number as a bool is whether it is not zero, and a bool as a number is one or zero: MSL
            # converts between vectors of numbers, and these two are written out.
            $inMsl = if ($name -eq 'Bool') { "(`$1 != $($other.Msl)$size($($other.MslZero)))" } elseif ($other.Name -eq 'Bool') { "select($msl($($kind.MslZero)), $msl($($kind.MslOne)), `$1)" } else { $msl }
            Both "        [$(Attributes @("($hlsl)", $glsl, $inMsl) (Model $model))] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($values); }"
            P $type $inMsl "$from value"
        }
        Gap

        $reads = (0..($size - 1) | ForEach-Object { "case $_`: return $($components[$_]);" }) -join ' '
        $writes = (0..($size - 1) | ForEach-Object { "case $_`: $($components[$_]) = value; break;" }) -join ' '
        Both "        [Native(`"[]`")] public extern $scalar this[int index] { get; set; }" "        public $scalar this[int index]"
        $script:cpu.Add('        {')
        $script:cpu.Add("            get { switch (index) { $reads default: throw new IndexOutOfRangeException(); } }")
        $script:cpu.Add("            set { switch (index) { $writes default: throw new IndexOutOfRangeException(); } }")
        $script:cpu.Add('        }')
        Gap

        $bools = "Bool$size"
        if ($name -ne 'Bool') {
            foreach ($operator in '+', '-', '*', '/', '%') {
                # HLSL has % of every kind. GLSL has no % of floats: what C# computes is the rest of a division
                # that is cut off. Its % of integers says nothing of a negative number, and has the sign of the
                # divisor where it is compiled for Vulkan, so the rest is written out for them as well.
                $inGlsl = if ($operator -ne '%') { $operator } elseif ($name -eq 'Float') { '($1 - $2 * trunc($1 / $2))' } elseif ($name -eq 'Int') { '($1 - $2 * ($1 / $2))' } else { $operator }
                # GLSL has trunc from 1.30 on and GLSL ES from 3.00 on: before them what is cut off is what is rounded down of the size, with the sign.
                $old = if ($operator -eq '%' -and $name -eq 'Float') { GlslBefore $bitsVersion '($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))' } else { '' }
                # MSL has no % of floats either, and fmod is that rest. Of its % of integers MSL says that the
                # result is undefined where one of them is negative, so for signed integers the rest is
                # written with the division.
                $vv = $operator
                $vs = $operator
                $sv = $operator
                if ($operator -eq '%' -and $name -eq 'Float') {
                    $vv = 'fmod'
                    $vs = "fmod(`$1, $msl(`$2))"
                    $sv = "fmod($msl(`$1), `$2)"
                }
                elseif ($operator -eq '%' -and $name -eq 'Int') {
                    $vv = '($1 - $2 * ($1 / $2))'
                    $vs = $vv
                    $sv = $vv
                }
                Operator $type $operator @($operator, $inGlsl, $vv) "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator right.$c" }))" -Glsl $old
                Operator $type $operator @($operator, $inGlsl, $vs) "$type left, $scalar right" "new $type($(Each $size { param($c) "left.$c $operator right" }))" -Glsl $old
                Operator $type $operator @($operator, $inGlsl, $sv) "$scalar left, $type right" "new $type($(Each $size { param($c) "left $operator right.$c" }))" -Glsl $old
            }
            if ($name -ne 'UInt') {
                Operator $type '-' '-' "$type value" "new $type($(Each $size { param($c) "-value.$c" }))"
            }
            if ($name -ne 'Float') {
                # The operators on the bits of an integer are of HLSL 4.0 (the struct of an unsigned vector
                # says so itself), of GLSL 1.30 and of GLSL ES 3.00.
                $bits = if ($kind.Model) { '' } else { Model '4, 0' }
                $bitwise = GlslSince $bitsVersion
                foreach ($operator in '&', '|', '^') {
                    Operator $type $operator $operator "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator right.$c" }))" -Hlsl $bits -Glsl $bitwise
                    Operator $type $operator $operator "$type left, $scalar right" "new $type($(Each $size { param($c) "left.$c $operator right" }))" -Hlsl $bits -Glsl $bitwise
                    Operator $type $operator $operator "$scalar left, $type right" "new $type($(Each $size { param($c) "left $operator right.$c" }))" -Hlsl $bits -Glsl $bitwise
                }
                Operator $type '~' '~' "$type value" "new $type($(Each $size { param($c) "~value.$c" }))" -Hlsl $bits -Glsl $bitwise
                $count = if ($name -eq 'UInt') { '(int)right' } else { 'right' }
                foreach ($operator in '<<', '>>') {
                    Operator $type $operator $operator "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator $count.$c" }))" -Hlsl $bits -Glsl $bitwise
                    Operator $type $operator $operator "$type left, int right" "new $type($(Each $size { param($c) "left.$c $operator right" }))" -Hlsl $bits -Glsl $bitwise
                }
            }
            # A comparison of two vectors is a vector of bool in HLSL and in MSL, as it is here. In GLSL it
            # is a function, and it takes two vectors; a function of MSL takes two vectors as well.
            $compare = [ordered]@{ '<' = 'lessThan'; '>' = 'greaterThan'; '<=' = 'lessThanEqual'; '>=' = 'greaterThanEqual'; '==' = 'equal'; '!=' = 'notEqual' }
            foreach ($operator in $compare.Keys) {
                $function = $compare[$operator]
                Operator $bools $operator @($operator, $function, $operator) "$type left, $type right" "new $bools($(Each $size { param($c) "left.$c $operator right.$c" }))"
                Operator $bools $operator @($operator, "$function(`$1, $glsl(`$2))", "(`$1 $operator $msl(`$2))") "$type left, $scalar right" "new $bools($(Each $size { param($c) "left.$c $operator right" }))"
                Operator $bools $operator @($operator, "$function($glsl(`$1), `$2)", "($msl(`$1) $operator `$2)") "$scalar left, $type right" "new $bools($(Each $size { param($c) "left $operator right.$c" }))"
            }
        }
        else {
            $compare = [ordered]@{ '==' = 'equal'; '!=' = 'notEqual' }
            foreach ($operator in $compare.Keys) {
                Operator $type $operator @($operator, $compare[$operator], $operator) "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator right.$c" }))"
            }
            Operator $type '!' @('!', 'not', '!') "$type value" "new $type($(Each $size { param($c) "!value.$c" }))"
            $and = '        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>'
            Both $and $and
            Operator $type '&' @('&&', "$glsl($(Each $size { param($c) "`$1.$($c.ToLowerInvariant()) && `$2.$($c.ToLowerInvariant())" }))", '&&') "$type left, $type right" "new $type($(Each $size { param($c) "left.$c && right.$c" }))"
            $or = '        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>'
            Both $or $or
            Operator $type '|' @('||', "$glsl($(Each $size { param($c) "`$1.$($c.ToLowerInvariant()) || `$2.$($c.ToLowerInvariant())" }))", '||') "$type left, $type right" "new $type($(Each $size { param($c) "left.$c || right.$c" }))"
        }
        Gap
        Swizzles $kind $size
        Flush $vectors
        $vectors.Add('    }')
    }
}
Save 'Vectors.cs' $vectors

# ---- Matrices --------------------------------------------------------------------------------

function Cells([int]$rows, [int]$columns, [scriptblock]$of, [string]$separator = ', ') {
    $all = @()
    foreach ($row in 1..$rows) { foreach ($column in 1..$columns) { $all += (& $of "M$row$column" $row $column) } }
    return $all -join $separator
}

$matrices = New-Object 'Collections.Generic.List[string]'
foreach ($line in (Header)) { $matrices.Add($line) }
$first = $true
foreach ($rows in 2..4) {
    foreach ($columns in 2..4) {
        $type = "Float${rows}x${columns}"
        $hlsl = "float${rows}x${columns}"
        $glsl = GlslType $type
        $msl = MslType $type
        $column = "float$rows"
        if (-not $first) { $matrices.Add('') }
        $first = $false
        $matrices.Add("    /// <summary>")
        $matrices.Add("    /// $rows rows of $columns numbers.")
        $matrices.Add("    ///  - In HLSL it is the type ${hlsl}.")
        $matrices.Add("    ///  - In GLSL it is the type ${glsl}, whose $rows columns are these rows: GLSL counts a matrix by")
        $matrices.Add("    ///    columns, and written that way a row, a cell and a list of all numbers are in GLSL what")
        $matrices.Add("    ///    they are here (m[1], the second row, is m[1] there).")
        $matrices.Add("    ///  - In MSL it is the type ${msl}: the same matrix, which MSL names by its $columns columns of $rows")
        $matrices.Add("    ///    numbers. A matrix of MSL is its columns (m[1] is the second column there), so a row, and")
        $matrices.Add("    ///    a list of all numbers row by row, are written out for MSL.")
        $matrices.Add("    /// </summary>")
        # A matrix that is not square is of GLSL 1.20 and GLSL ES 3.00.
        $matrices.Add("    [$(Attributes @($hlsl, $glsl, $msl) '' $(if ($rows -ne $columns) { GlslSince '120, 300' }))]")
        $matrices.Add("    public struct $type")
        $matrices.Add('    {')
        foreach ($row in 1..$rows) {
            foreach ($at in 1..$columns) {
                # A cell: its name in HLSL, its row and column in GLSL (whose columns are the rows), its column and row in MSL.
                $matrices.Add("        [$(Attributes @("_$row$at", "[$($row - 1)][$($at - 1)]", "[$($at - 1)][$($row - 1)]"))] public float M$row$at;")
            }
        }
        $matrices.Add('')
        $script:ext = New-Object 'Collections.Generic.List[string]'
        $script:cpu = New-Object 'Collections.Generic.List[string]'

        # A matrix of MSL made of one value for each column: "f(0), f(1), ...".
        function Columns([scriptblock]$of) {
            return "$msl($((0..($columns - 1) | ForEach-Object { & $of $_ }) -join ', '))"
        }

        $cells = Cells $rows $columns { param($cell) "float $($cell.ToLowerInvariant())" }
        # The numbers are given row by row, and a matrix of MSL is made of its columns.
        $byColumns = Columns { param($at) "$column($((1..$rows | ForEach-Object { '$' + (($_ - 1) * $columns + $at + 1) }) -join ', '))" }
        Both "        [$(Attributes @($hlsl, $glsl, $byColumns))] public extern $type($cells);" "        public $type($cells) { $(Cells $rows $columns { param($cell) "$cell = $($cell.ToLowerInvariant());" } ' ') }"
        P $type $byColumns $cells
        $rowParameters = (1..$rows | ForEach-Object { "Float$columns row$_" }) -join ', '
        $summary = '        /// <summary>The matrix with these rows.</summary>'
        Both $summary $summary
        # MSL: the matrix whose columns are the rows, turned around.
        $ofRows = "transpose(float${rows}x${columns}($((1..$rows | ForEach-Object { '$' + $_ }) -join ', ')))"
        Both "        [$(Attributes @($hlsl, $glsl, $ofRows))] public extern $type($rowParameters);" "        public $type($rowParameters) { $(Cells $rows $columns { param($cell, $row, $at) "$cell = row$row.$($components[$at - 1]);" } ' ') }"
        P $type $ofRows $rowParameters
        $summary = '        /// <summary>Every number of the matrix is the value.</summary>'
        Both $summary $summary
        # In HLSL a number is cast to the matrix. One number as the argument of a matrix of GLSL or of MSL
        # is the matrix with it on the diagonal, so there the matrix is made of vectors of the number.
        $everywhereGlsl = "$glsl($((1..$rows | ForEach-Object { "vec$columns(`$1)" }) -join ', '))"
        $everywhereMsl = Columns { "$column(`$1)" }
        Both "        [$(Attributes @("($hlsl)", $everywhereGlsl, $everywhereMsl))] public extern $type(float value);" "        public $type(float value) { $(Cells $rows $columns { param($cell) "$cell = value;" } ' ') }"
        P $type $everywhereMsl 'float value'
        Gap
        foreach ($otherRows in $rows..4) {
            foreach ($otherColumns in $columns..4) {
                if ($otherRows -eq $rows -and $otherColumns -eq $columns) { continue }
                $summary = "        /// <summary>The first $rows rows and $columns columns of the matrix.</summary>"
                Both $summary $summary
                $from = "Float${otherRows}x${otherColumns}"
                # MSL makes no matrix of a larger one: the first columns, and of each the first numbers.
                $part = if ($otherRows -eq $rows) { '' } else { '.' + 'xyzw'.Substring(0, $rows) }
                $smaller = Columns { param($at) "`$1[$at]$part" }
                # A matrix made of a matrix is of GLSL 1.20; every GLSL ES has it.
                Both "        [$(Attributes @("($hlsl)", $glsl, $smaller) '' (GlslSince '120, 100'))] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($(Cells $rows $columns { param($cell) "value.$cell" })); }"
                P $type $smaller "$from value"
            }
        }
        $summary = '        /// <summary>A row of the matrix.</summary>'
        Both $summary $summary
        $reads = (1..$rows | ForEach-Object { $row = $_; "case $($row - 1): return new Float$columns($((1..$columns | ForEach-Object { "M$row$_" }) -join ', '));" }) -join ' '
        $writes = (1..$rows | ForEach-Object { $row = $_; "case $($row - 1): $((1..$columns | ForEach-Object { "M$row$_ = value.$($components[$_ - 1]);" }) -join ' ') break;" }) -join ' '
        # A matrix of MSL is its columns, and a row is put together of them: "row" is what the emitter writes that with.
        Both "        [$(Attributes @('[]', '[]', 'row'))] public extern Float$columns this[int row] { get; set; }" "        public Float$columns this[int row]"
        $script:cpu.Add('        {')
        $script:cpu.Add("            get { switch (row) { $reads default: throw new IndexOutOfRangeException(); } }")
        $script:cpu.Add("            set { switch (row) { $writes default: throw new IndexOutOfRangeException(); } }")
        $script:cpu.Add('        }')
        Gap
        foreach ($operator in '+', '-', '*', '/') {
            if ($operator -eq '*') {
                $summary = '        /// <summary>Each number times the same number of the other. The matrix product is Shader.Mul.</summary>'
                Both $summary $summary
            }
            # In GLSL "*" of two matrices is the matrix product.
            $twoGlsl = if ($operator -eq '*') { 'matrixCompMult' } else { $operator }
            # MSL adds and subtracts two matrices and multiplies a matrix by a number. Everything else it has
            # no operator for ("*" of two matrices is the matrix product), so it is written column by column.
            $twoMsl = if ($operator -in '+', '-') { $operator } else { Columns { param($at) "`$1[$at] $operator `$2[$at]" } }
            $withNumber = if ($operator -eq '*') { $operator } else { Columns { param($at) "`$1[$at] $operator `$2" } }
            $numberWith = if ($operator -eq '*') { $operator } else { Columns { param($at) "`$1 $operator `$2[$at]" } }
            Operator $type $operator @($operator, $twoGlsl, $twoMsl) "$type left, $type right" "new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right.$cell" }))"
            Operator $type $operator @($operator, $operator, $withNumber) "$type left, float right" "new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right" }))"
            Operator $type $operator @($operator, $operator, $numberWith) "float left, $type right" "new $type($(Cells $rows $columns { param($cell) "left $operator right.$cell" }))"
        }
        Operator $type '-' @('-', '-', (Columns { param($at) "-`$1[$at]" })) "$type value" "new $type($(Cells $rows $columns { param($cell) "-value.$cell" }))"
        Flush $matrices
        $matrices.Add('    }')
    }
}
Save 'Matrices.cs' $matrices

# ---- The functions of a shader ---------------------------------------------------------------

$intrinsics = New-Object 'Collections.Generic.List[string]'
foreach ($line in (Header)) { $intrinsics.Add($line) }
$intrinsics.Add('    public abstract partial class Shader')
$intrinsics.Add('    {')
$script:ext = New-Object 'Collections.Generic.List[string]'
$script:cpu = New-Object 'Collections.Generic.List[string]'
$script:group = $false

function Group([string]$title) {
    if ($script:notGlsl) { $script:ext.Add('#endif') }
    $script:notGlsl = $false
    if ($script:group) { Gap }
    $script:group = $true
    Both "        // ---- $title" "        // ---- $title"
}

function SizeOf([string]$type) {
    if ($type -match '^(Float|Int|UInt|Bool)([234])$') { return [int]$Matches[2] }
    return 1
}

# HLSL: what a pixel shader of HLSL 1.1 to 1.4 cannot do, as its compiler says (fxc /LD, measured).
$pixel2 = 'Acos', 'Asin', 'Atan', 'Ceil', 'Cos', 'Cosh', 'Ddx', 'Ddy', 'Degrees', 'Exp', 'Exp2', 'Floor', 'Frac', 'Fwidth', 'Log', 'Log10', 'Log2',
    'Normalize', 'Radians', 'Round', 'Rsqrt', 'Sin', 'Sinh', 'Sqrt', 'Tan', 'Tanh', 'Trunc', 'Atan2', 'Fmod', 'Ldexp', 'Pow', 'Refract',
    'Length', 'Distance', 'IsNan', 'IsInf', 'SinCos', 'Modf', 'Determinant', 'Lit'
$pixel14 = 'Min', 'Max', 'Clamp', 'Step', 'Sign'
# The derivatives are instructions of the pixel shaders 2.a and of 3.0 and later: ps_2_0 and ps_2_b have none (fxc, measured).
$pixel2a = 'Ddx', 'Ddy', 'Fwidth'
function Pixel([string]$name) {
    if ($pixel2a -contains $name) { return '2, 0, "a"' }
    if ($pixel2 -contains $name) { return '2, 0' }
    if ($pixel14 -contains $name) { return '1, 4' }
    return $null
}

# One function. $native is what it is in each language (Three): the name of a function, and in
# GLSL and MSL also an expression of its arguments ($1, $2) or statements that each end with ";".
#   -Model   the first version of HLSL that has it, where not every one does. Without it, the first
#            version whose pixel functions have it is the one of its name (Pixel).
#   -Glsl    the first versions of GLSL that have it, where not every one does
#   -Old     what it is in GLSL before the versions of $bitsVersion, where it is written another way there
#   -Msl     the first version of MSL that has it, where not every one does
# $body is its C# body for a build with real .NET:
#   null             nothing a CPU can do (a derivative, a texture): the function throws
#   "{ ... }"        the body as it stands
#   anything else    the value of one component, where {name} is the parameter of that name, or
#                    its component when the parameter is a vector. With -Whole it is the value
#                    of the whole function and names its parameters as they are.
function Add([string]$return, [string]$name, $native, [string]$parameters, [string]$body, [switch]$Whole, [string]$Model, [string]$Glsl, [string]$Old, [string]$Msl) {
    $names = Three $native
    $hlslMore = Model $Model
    $pixelModel = Pixel $name
    if ($pixelModel -and -not $Model) { $hlslMore = "PixelShaderModel($pixelModel)" }
    $glslMore = if ($Old) { GlslBefore $bitsVersion $Old } else { GlslSince $Glsl }
    # An extension of the target that gives the function to versions of GLSL without it.
    if ($script:byExtension.ContainsKey($name)) {
        $extension = "GlslExtension(`"$($script:byExtension[$name])`")"
        $glslMore = if ($glslMore) { "$glslMore, $extension" } else { $extension }
    }
    Extern "        [$(Attributes $names $hlslMore $glslMore (MslSince $Msl))] public static extern $return $name($parameters);" ($null -ne $names[1])
    P $return $names[2] $parameters 'function' $Msl
    $head = "        public static $return $name($parameters)"
    if (-not $body) {
        $script:cpu.Add("$head { throw new NotSupportedException(`"Shader.$name cannot run on the CPU.`"); }")
        return
    }
    if ($body.StartsWith('{ ')) {
        $script:cpu.Add("$head $body")
        return
    }
    if ($Whole) {
        $script:cpu.Add("$head { return $body; }")
        return
    }
    $names = @{}
    foreach ($parameter in $parameters.Split(',')) {
        $words = $parameter.Trim().Split(' ')
        $names[$words[-1]] = SizeOf $words[-2]
    }
    $size = SizeOf $return
    $values = @()
    foreach ($index in 0..($size - 1)) {
        $value = $body
        foreach ($parameter in $names.Keys) {
            $with = if ($names[$parameter] -eq 1) { $parameter } else { "$parameter.$($components[$index])" }
            $value = $value.Replace("{$parameter}", $with)
        }
        $values += $value
    }
    if ($size -eq 1) { $script:cpu.Add("$head { return $($values[0]); }") }
    else { $script:cpu.Add("$head { return new $return($($values -join ', ')); }") }
}

$F = 'float', 'Float2', 'Float3', 'Float4'
$I = 'int', 'Int2', 'Int3', 'Int4'
$U = 'uint', 'UInt2', 'UInt3', 'UInt4'
$B = 'bool', 'Bool2', 'Bool3', 'Bool4'

# The functions have the names of HLSL in C# case (lerp is Lerp). Where GLSL or MSL has another
# name for one, or none and the function is written with what the language has, the attributes
# say so, and the comment of the group names the ones a reader would look for.
Group 'One value in, the same shape out. GLSL: Frac is fract, Rsqrt is inversesqrt, Ddx and Ddy are dFdx and dFdy, and it has no log10 and no saturate. MSL: Abs is fabs, Frac is fract, Ddx and Ddy are dfdx and dfdy, Round is rint (a half goes to the even number), and it has no degrees and no radians'
# The name of the function in HLSL, in GLSL and in MSL, and its C# body.
$unary = [ordered]@{
    Abs = @('abs', 'abs', 'fabs'), 'MathF.Abs({x})'; Acos = 'acos', 'MathF.Acos({x})'; Asin = 'asin', 'MathF.Asin({x})'; Atan = 'atan', 'MathF.Atan({x})'
    Ceil = 'ceil', 'MathF.Ceiling({x})'; Cos = 'cos', 'MathF.Cos({x})'; Cosh = 'cosh', 'MathF.Cosh({x})'; Ddx = @('ddx', 'dFdx', 'dfdx'), $null; Ddy = @('ddy', 'dFdy', 'dfdy'), $null
    Degrees = @('degrees', 'degrees', '($1 * 57.29577951308232f)'), '{x} * (180f / MathF.PI)'; Exp = 'exp', 'MathF.Exp({x})'; Exp2 = 'exp2', 'MathF.Pow(2f, {x})'; Floor = 'floor', 'MathF.Floor({x})'
    Frac = @('frac', 'fract', 'fract'), '{x} - MathF.Floor({x})'; Fwidth = 'fwidth', $null; Log = 'log', 'MathF.Log({x})'; Log10 = @('log10', '(log($1) * 0.4342944819032518)', 'log10'), 'MathF.Log10({x})'
    Log2 = 'log2', 'MathF.Log2({x})'; Normalize = 'normalize', 'x / Length(x)'; Radians = @('radians', 'radians', '($1 * 0.017453292519943295f)'), '{x} * (MathF.PI / 180f)'
    Round = @('round', 'round', 'rint'), 'MathF.Round({x})'; Rsqrt = @('rsqrt', 'inversesqrt', 'rsqrt'), '1f / MathF.Sqrt({x})'; Saturate = @('saturate', 'clamp($1, 0.0, 1.0)', 'saturate'), 'MathF.Min(MathF.Max({x}, 0f), 1f)'
    Sign = 'sign', '{x} > 0f ? 1f : ({x} < 0f ? -1f : 0f)'; Sin = 'sin', 'MathF.Sin({x})'; Sinh = 'sinh', 'MathF.Sinh({x})'; Sqrt = 'sqrt', 'MathF.Sqrt({x})'
    Tan = 'tan', 'MathF.Tan({x})'; Tanh = 'tanh', 'MathF.Tanh({x})'; Trunc = 'trunc', 'MathF.Truncate({x})'
}
# GLSL: the functions not every version has: the hyperbolic ones, round and trunc are of GLSL 1.30
# and GLSL ES 3.00, and GLSL ES has the slopes (dFdx, dFdy, fwidth) from 3.00 on.
$unarySince = @{ Cosh = $bitsVersion; Sinh = $bitsVersion; Tanh = $bitsVersion; Round = $bitsVersion; Trunc = $bitsVersion; Ddx = '110, 300'; Ddy = '110, 300'; Fwidth = '110, 300' }
foreach ($name in $unary.Keys) {
    foreach ($type in $F) {
        if ($name -eq 'Normalize' -and $type -eq 'float') { continue }
        Add $type $name $unary[$name][0] "$type x" $unary[$name][1] -Whole:($name -eq 'Normalize') -Glsl $unarySince[$name]
    }
}
foreach ($type in $F) { Add $type 'Rcp' @('rcp', '(1.0 / $1)', '(1.0f / $1)') "$type x" '1f / {x}' -Model '5, 0' }
foreach ($type in $I) { Add $type 'Abs' 'abs' "$type x" 'Math.Abs({x})' -Glsl $bitsVersion }
# MSL has sign for floats only: an integer between -1 and 1 is its sign.
foreach ($type in $I) {
    $inMsl = if ($type -eq 'int') { 'clamp($1, -1, 1)' } else { "clamp(`$1, $(MslType $type)(-1), $(MslType $type)(1))" }
    Add $type 'Sign' @('sign', 'sign', $inMsl) "$type x" 'Math.Sign({x})' -Glsl $bitsVersion
}

Group 'Two values. GLSL: Atan2 is atan of two values, and Fmod is written out, the rest of a division that is cut off, where mod of GLSL rounds down. GLSL has no ldexp of a float, and MSL has it with a whole exponent only'
$fmod = '($1 - $2 * trunc($1 / $2))'
$fmodOld = '($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))'
foreach ($type in $F) { Add $type 'Atan2' @('atan2', 'atan($1, $2)', 'atan2') "$type y, $type x" 'MathF.Atan2({y}, {x})' }
foreach ($type in $F) { Add $type 'Fmod' @('fmod', $fmod, 'fmod') "$type x, $type y" '{x} % {y}' -Old $fmodOld }
foreach ($type in $F) { Add $type 'Ldexp' @('ldexp', '($1 * exp2($2))', '($1 * exp2($2))') "$type x, $type exponent" '{x} * MathF.Pow(2f, {exponent})' }
foreach ($type in $F) { Add $type 'Max' 'max' "$type x, $type y" 'MathF.Max({x}, {y})' }
foreach ($type in $F) { Add $type 'Min' 'min' "$type x, $type y" 'MathF.Min({x}, {y})' }
foreach ($type in $F) { Add $type 'Pow' 'pow' "$type x, $type y" 'MathF.Pow({x}, {y})' }
foreach ($type in $F) { Add $type 'Step' 'step' "$type y, $type x" '{x} >= {y} ? 1f : 0f' }
# A function of MSL takes its arguments in one type, so a number beside a vector is made a vector.
foreach ($type in $F[1..3]) {
    $v = MslType $type
    Add $type 'Fmod' @('fmod', $fmod, "fmod(`$1, $v(`$2))") "$type x, float y" '{x} % {y}' -Old $fmodOld
    Add $type 'Max' @('max', 'max', "max(`$1, $v(`$2))") "$type x, float y" 'MathF.Max({x}, {y})'
    Add $type 'Min' @('min', 'min', "min(`$1, $v(`$2))") "$type x, float y" 'MathF.Min({x}, {y})'
    Add $type 'Pow' @('pow', "pow(`$1, $(GlslType $type)(`$2))", "pow(`$1, $v(`$2))") "$type x, float y" 'MathF.Pow({x}, {y})'
    Add $type 'Step' @('step', 'step', "step($v(`$1), `$2)") "float y, $type x" '{x} >= {y} ? 1f : 0f'
}
foreach ($types in $I, $U) {
    $model = if ($types[0] -eq 'uint') { '4, 0' } else { $null }
    foreach ($type in $types) {
        Add $type 'Max' 'max' "$type x, $type y" 'Math.Max({x}, {y})' -Model $model -Glsl $bitsVersion
        Add $type 'Min' 'min' "$type x, $type y" 'Math.Min({x}, {y})' -Model $model -Glsl $bitsVersion
    }
}
foreach ($type in $F[1..3]) { Add $type 'Reflect' 'reflect' "$type incident, $type normal" 'incident - normal * (2f * Dot(incident, normal))' -Whole }
foreach ($type in $F[1..3]) {
    Add $type 'Refract' 'refract' "$type incident, $type normal, float index" "{ float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new $type(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }"
}
Add 'Float3' 'Cross' 'cross' 'Float3 x, Float3 y' 'new Float3(x.Y * y.Z - x.Z * y.Y, x.Z * y.X - x.X * y.Z, x.X * y.Y - x.Y * y.X)' -Whole

Group 'Three values. In GLSL and in MSL Lerp is mix, and neither has mad or lit'
foreach ($type in $F) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($type in $F[1..3]) { Add $type 'Clamp' @('clamp', 'clamp', "clamp(`$1, $(MslType $type)(`$2), $(MslType $type)(`$3))") "$type x, float min, float max" 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($types in $I, $U) {
    $model = if ($types[0] -eq 'uint') { '4, 0' } else { $null }
    foreach ($type in $types) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" 'Math.Min(Math.Max({x}, {min}), {max})' -Model $model -Glsl $bitsVersion }
}

foreach ($type in $F) { Add $type 'Lerp' @('lerp', 'mix', 'mix') "$type x, $type y, $type s" '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F[1..3]) { Add $type 'Lerp' @('lerp', 'mix', "mix(`$1, `$2, $(MslType $type)(`$3))") "$type x, $type y, float s" '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F) { Add $type 'SmoothStep' 'smoothstep' "$type min, $type max, $type x" 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F[1..3]) { Add $type 'SmoothStep' @('smoothstep', 'smoothstep', "smoothstep($(MslType $type)(`$1), $(MslType $type)(`$2), `$3)") "float min, float max, $type x" 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F) { Add $type 'Mad' @('mad', '($1 * $2 + $3)', '($1 * $2 + $3)') "$type m, $type a, $type b" '{m} * {a} + {b}' -Model '5, 0' }
foreach ($type in $F[1..3]) { Add $type 'FaceForward' 'faceforward' "$type normal, $type incident, $type geometryNormal" 'Dot(incident, geometryNormal) < 0f ? normal : -normal' -Whole }
Add 'Float4' 'Lit' @('lit', 'vec4(1.0, max(0.0, $1), ($1 < 0.0 || $2 < 0.0) ? 0.0 : pow($2, $3), 1.0)', 'float4(1.0f, max(0.0f, $1), (($1 < 0.0f) || ($2 < 0.0f)) ? 0.0f : pow($2, $3), 1.0f)') 'float nDotL, float nDotH, float m' 'new Float4(1f, MathF.Max(0f, nDotL), (nDotL < 0f || nDotH < 0f) ? 0f : MathF.Pow(nDotH, m), 1f)' -Whole

Group 'A number out. dot of GLSL is for floats; length, distance and dot of MSL are for vectors of floats'
foreach ($type in $F) {
    $body = if ($type -eq 'float') { 'MathF.Abs(x)' } else { 'MathF.Sqrt(Dot(x, x))' }
    Add 'float' 'Length' @('length', 'length', $(if ($type -eq 'float') { 'fabs' } else { 'length' })) "$type x" $body -Whole
}
foreach ($type in $F) { Add 'float' 'Distance' @('distance', 'distance', $(if ($type -eq 'float') { 'fabs($1 - $2)' } else { 'distance' })) "$type x, $type y" 'Length(x - y)' -Whole }
foreach ($types in $F, $I[1..3]) {
    foreach ($type in $types) {
        $size = SizeOf $type
        $body = if ($size -eq 1) { 'x * y' } else { Each $size { param($c) "x.$c * y.$c" } ' + ' }
        $return = if ($type.StartsWith('Int')) { 'int' } else { 'float' }
        $written = '(' + (Each $size { param($c) "`$1.$($c.ToLowerInvariant()) * `$2.$($c.ToLowerInvariant())" } ' + ') + ')'
        $inGlsl = if ($type.StartsWith('Int')) { $written } else { 'dot' }
        $inMsl = if ($type.StartsWith('Int')) { $written } elseif ($size -eq 1) { '($1 * $2)' } else { 'dot' }
        Add $return 'Dot' @('dot', $inGlsl, $inMsl) "$type x, $type y" $body -Whole
    }
}

Group 'Tests. all and any of GLSL and of MSL take a vector of bool'
foreach ($types in $F, $I, $B) {
    $test = if ($types[0] -eq 'float') { ' != 0f' } elseif ($types[0] -eq 'int') { ' != 0' } else { '' }
    $zeroGlsl = if ($types[0] -eq 'float') { '0.0' } elseif ($types[0] -eq 'int') { '0' } else { $null }
    $zeroMsl = if ($types[0] -eq 'float') { '0.0f' } elseif ($types[0] -eq 'int') { '0' } else { $null }
    foreach ($type in $types) {
        $size = SizeOf $type
        $all = if ($size -eq 1) { "x$test" } else { Each $size { param($c) "x.$c$test" } ' && ' }
        $any = if ($size -eq 1) { "x$test" } else { Each $size { param($c) "x.$c$test" } ' || ' }
        if ($size -eq 1) {
            $oneGlsl = if ($zeroGlsl) { "(`$1 != $zeroGlsl)" } else { '$1' }
            $oneMsl = if ($zeroMsl) { "(`$1 != $zeroMsl)" } else { '$1' }
            Add 'bool' 'All' @('all', $oneGlsl, $oneMsl) "$type x" $all -Whole
            Add 'bool' 'Any' @('any', $oneGlsl, $oneMsl) "$type x" $any -Whole
        }
        else {
            $setGlsl = if ($zeroGlsl) { "(notEqual(`$1, $(GlslType $type)($zeroGlsl)))" } else { '' }
            $setMsl = if ($zeroMsl) { "(`$1 != $(MslType $type)($zeroMsl))" } else { '' }
            Add 'bool' 'All' @('all', "all$setGlsl", "all$setMsl") "$type x" $all -Whole
            Add 'bool' 'Any' @('any', "any$setGlsl", "any$setMsl") "$type x" $any -Whole
        }
    }
}
foreach ($index in 0..3) {
    Add $B[$index] 'IsNan' 'isnan' "$($F[$index]) x" 'float.IsNaN({x})' -Glsl $bitsVersion
    Add $B[$index] 'IsInf' 'isinf' "$($F[$index]) x" 'float.IsInfinity({x})' -Glsl $bitsVersion
}
foreach ($type in $F) {
    # In GLSL and in MSL a statement, which a call of a method that returns nothing is: "if (x < 0.0) discard;".
    $belowGlsl = if ($type -eq 'float') { '$1 < 0.0' } else { "any(lessThan(`$1, $(GlslType $type)(0.0)))" }
    $belowMsl = if ($type -eq 'float') { '$1 < 0.0f' } else { "any(`$1 < $(MslType $type)(0.0f))" }
    Add 'void' 'Clip' @('clip', "if ($belowGlsl) discard", "if ($belowMsl) discard_fragment()") "$type x"
}

Group 'More than one result. GLSL and MSL have no sincos'
foreach ($type in $F) { Add 'void' 'SinCos' @('sincos', '$2 = sin($1); $3 = cos($1);', '$2 = sin($1); $3 = cos($1);') "$type x, out $type s, out $type c" '{ s = Sin(x); c = Cos(x); }' }
foreach ($type in $F) { Add $type 'Modf' 'modf' "$type x, out $type integer" '{ integer = Trunc(x); return x - integer; }' -Glsl $bitsVersion }

Group 'Matrices. Mul is the matrix product; * multiplies number by number'
function Det3([string[]]$m) {
    # The cells of three rows, row by row.
    return "$($m[0]) * ($($m[4]) * $($m[8]) - $($m[5]) * $($m[7])) - $($m[1]) * ($($m[3]) * $($m[8]) - $($m[5]) * $($m[6])) + $($m[2]) * ($($m[3]) * $($m[7]) - $($m[4]) * $($m[6]))"
}
# A matrix of this library is in GLSL the matrix with its rows as columns (Matrices.cs), so the
# product "x times y" is there "y * x", for two matrices and for a matrix and a vector alike. In
# MSL it is the same matrix, so the product is the "*" of MSL.
$product = @('mul', '($2 * $1)', '($1 * $2)')
foreach ($rows in 2..4) {
    foreach ($columns in 2..4) {
        $matrix = "Float${rows}x${columns}"
        $vectorTimes = (1..$columns | ForEach-Object { $column = $_; (1..$rows | ForEach-Object { "x.$($components[$_ - 1]) * y.M$_$column" }) -join ' + ' }) -join ', '
        Add "Float$columns" 'Mul' $product "Float$rows x, $matrix y" "new Float$columns($vectorTimes)" -Whole
        $timesVector = (1..$rows | ForEach-Object { $row = $_; (1..$columns | ForEach-Object { "x.M$row$_ * y.$($components[$_ - 1])" }) -join ' + ' }) -join ', '
        Add "Float$rows" 'Mul' $product "$matrix x, Float$columns y" "new Float$rows($timesVector)" -Whole
        foreach ($other in 2..4) {
            $cells = @()
            foreach ($row in 1..$rows) { foreach ($column in 1..$other) { $cells += ((1..$columns | ForEach-Object { "x.M$row$_ * y.M$_$column" }) -join ' + ') } }
            Add "Float${rows}x${other}" 'Mul' $product "$matrix x, Float${columns}x${other} y" "new Float${rows}x${other}($($cells -join ', '))" -Whole
        }
        $transposed = @()
        foreach ($column in 1..$columns) { foreach ($row in 1..$rows) { $transposed += "x.M$row$column" } }
        Add "Float${columns}x${rows}" 'Transpose' 'transpose' "$matrix x" "new Float${columns}x${rows}($($transposed -join ', '))" -Whole -Glsl '120, 300'
        if ($rows -eq $columns) {
            $body = switch ($rows) {
                2 { 'x.M11 * x.M22 - x.M12 * x.M21' }
                3 { Det3 @('x.M11', 'x.M12', 'x.M13', 'x.M21', 'x.M22', 'x.M23', 'x.M31', 'x.M32', 'x.M33') }
                4 {
                    $terms = @()
                    foreach ($column in 1..4) {
                        $minor = @()
                        foreach ($row in 2..4) { foreach ($other in 1..4) { if ($other -ne $column) { $minor += "x.M$row$other" } } }
                        $sign = if ($column % 2 -eq 1) { '+' } else { '-' }
                        $terms += "$sign x.M1$column * ($(Det3 $minor))"
                    }
                    ($terms -join ' ').TrimStart('+', ' ')
                }
            }
            Add 'float' 'Determinant' 'determinant' "$matrix x" $body -Whole -Glsl '150, 300'
        }
    }
}

Group 'The bits of a number. HLSL has them from 4.0 on, and the functions that count and find bits from 5.0 on. GLSL: the bits of a float are of GLSL 3.30 and GLSL ES 3.00, the functions that count and find bits of GLSL 4.00 and GLSL ES 3.10. MSL: as_type reads the bits of one type as another, CountBits is popcount, reverse_bits is of MSL 2.1, and the highest and the lowest bit are found with clz and ctz'
$floatBits = '330, 300'
foreach ($index in 0..3) {
    Add $F[$index] 'AsFloat' @('asfloat', 'intBitsToFloat', "as_type<$(MslType $F[$index])>") "$($I[$index]) x" 'BitConverter.Int32BitsToSingle({x})' -Model '4, 0' -Glsl $floatBits
    Add $F[$index] 'AsFloat' @('asfloat', 'uintBitsToFloat', "as_type<$(MslType $F[$index])>") "$($U[$index]) x" 'BitConverter.UInt32BitsToSingle({x})' -Model '4, 0' -Glsl $floatBits
    Add $I[$index] 'AsInt' @('asint', 'floatBitsToInt', "as_type<$(MslType $I[$index])>") "$($F[$index]) x" 'BitConverter.SingleToInt32Bits({x})' -Model '4, 0' -Glsl $floatBits
    Add $I[$index] 'AsInt' @('asint', (GlslType $I[$index]), "as_type<$(MslType $I[$index])>") "$($U[$index]) x" 'unchecked((int){x})' -Model '4, 0' -Glsl $bitsVersion
    Add $U[$index] 'AsUInt' @('asuint', 'floatBitsToUint', "as_type<$(MslType $U[$index])>") "$($F[$index]) x" 'BitConverter.SingleToUInt32Bits({x})' -Model '4, 0' -Glsl $floatBits
    Add $U[$index] 'AsUInt' @('asuint', (GlslType $U[$index]), "as_type<$(MslType $U[$index])>") "$($I[$index]) x" 'unchecked((uint){x})' -Model '4, 0' -Glsl $bitsVersion
}
$bits = '400, 310'
foreach ($type in $U) {
    $v = MslType $type
    # The functions of GLSL return an int for each number.
    Add $type 'CountBits' @('countbits', "$(GlslType $type)(bitCount(`$1))", 'popcount') "$type x" '(uint)System.Numerics.BitOperations.PopCount({x})' -Model '5, 0' -Glsl $bits
    Add $type 'ReverseBits' @('reversebits', 'bitfieldReverse', 'reverse_bits') "$type x" $null -Model '5, 0' -Glsl $bits -Msl $reverseVersion
    # MSL: the number of the highest bit that is set, counted from the lowest, and all bits set for zero: clz of zero is 32.
    Add $type 'FirstBitHigh' @('firstbithigh', "$(GlslType $type)(findMSB(`$1))", $(if ($type -eq 'uint') { '(31u - clz($1))' } else { "($v(31u) - clz(`$1))" })) "$type x" $null -Model '5, 0' -Glsl $bits
    # MSL: ctz of zero is 32, and no bit is found there.
    Add $type 'FirstBitLow' @('firstbitlow', "$(GlslType $type)(findLSB(`$1))", $(if ($type -eq 'uint') { '(($1 == 0u) ? 4294967295u : ctz($1))' } else { "select(ctz(`$1), $v(4294967295u), `$1 == $v(0u))" })) "$type x" $null -Model '5, 0' -Glsl $bits
}
# MSL: of a negative number the highest bit that is not set.
foreach ($type in $I) {
    $v = MslType $type
    Add $type 'FirstBitHigh' @('firstbithigh', 'findMSB', $(if ($type -eq 'int') { '(31 - clz(($1 < 0) ? (~$1) : $1))' } else { "($v(31) - clz(select(`$1, ~`$1, `$1 < $v(0))))" })) "$type x" $null -Model '5, 0' -Glsl $bits
}

# long and ulong are the integers of 64 bits, as numbers only: HLSL has them from 6.0 on (int64_t
# and uint64_t; it has vectors of them, CS2X not yet), a shader of MSL computes with them from
# MSL 2.3 on, and GLSL has none, so these functions are not there in a build for GLSL. An int with
# a uint is a long in C#, so "Max(i, u)" is the function of long here, as "i + u" is a long: the
# analyzer says which version that needs.
Group 'The 64-bit integers of HLSL 6.0 and of MSL 2.3. GLSL has none'
Add 'long' 'Abs' @('abs', $null, '(($1 < 0L) ? (-$1) : $1)') 'long x' 'Math.Abs({x})' -Model '6, 0' -Msl $longVersion
Add 'int' 'Sign' @('sign', $null, '(int($1 > 0L) - int($1 < 0L))') 'long x' 'Math.Sign({x})' -Model '6, 0' -Msl $longVersion
foreach ($type in 'long', 'ulong') {
    Add $type 'Max' @('max', $null, '(($1 > $2) ? $1 : $2)') "$type x, $type y" 'Math.Max({x}, {y})' -Model '6, 0' -Msl $longVersion
    Add $type 'Min' @('min', $null, '(($1 < $2) ? $1 : $2)') "$type x, $type y" 'Math.Min({x}, {y})' -Model '6, 0' -Msl $longVersion
    Add $type 'Clamp' @('clamp', $null, '(($1 < $2) ? $2 : (($1 > $3) ? $3 : $1))') "$type x, $type min, $type max" 'Math.Min(Math.Max({x}, {min}), {max})' -Model '6, 0' -Msl $longVersion
}

$script:cpu.Add('')
$script:cpu.Add('        private static float SmoothStepOf(float min, float max, float x)')
$script:cpu.Add('        {')
$script:cpu.Add('            float t = MathF.Min(MathF.Max((x - min) / (max - min), 0f), 1f);')
$script:cpu.Add('            return t * t * (3f - 2f * t);')
$script:cpu.Add('        }')
Flush $intrinsics
$intrinsics.Add('    }')
Save 'Intrinsics.cs' $intrinsics

# ---- Textures --------------------------------------------------------------------------------

$textures = New-Object 'Collections.Generic.List[string]'
foreach ($line in @(
        '// Written by Generate.ps1. Do not edit: change the script and run it.',
        '',
        'namespace CS2X',
        '{',
        '    // Textures and samplers are written as HLSL 4.0 and later has them: a texture, and a sampler',
        '    // that says how it is read. A field of a shader with one of these types is a texture or a',
        '    // sampler the program is given. What a method of a texture is in each language its attributes',
        '    // say, as everywhere in this library.',
        '    //',
        '    // HLSL: the method of the texture ("Sample"). HLSL before 4.0 has one sampler for each texture:',
        '    // there the emitter writes the texture as that sampler (sampler2D) and the read as tex2D, and',
        '    // the sampler field is only a name in the metadata.',
        '    //',
        '    // GLSL: an expression in which $s is the texture read with the sampler that is the first',
        '    // argument, and $t the texture alone. GLSL for OpenGL has one thing for both, a sampler2D:',
        '    // there the emitter writes the texture as that, and the sampler field is only a name in the',
        '    // metadata, which says which texture it belongs to. GLSL for Vulkan has both apart (texture2D',
        '    // and sampler). GLSL has one function for every kind of texture from 1.30 on, and GLSL ES',
        '    // from 3.00 on ("texture"). Before them each kind has its own ("texture2D", "textureCube"),',
        '    // and a pixel function reads neither a level it names nor with slopes it gives, nor one texel',
        '    // by its number; a texture of layers is not there, and GLSL ES 1.00 has none of three',
        '    // dimensions. Some of that an extension of the target gives those versions ([GlslExtension]).',
        '    //',
        '    // MSL: an expression in which $t is the texture; the sampler is the first argument. A texture',
        '    // is read with its function "sample", which takes the sampler, and one texel with "read". How',
        '    // a texture is read beside its place (a level, a bias, slopes) is an argument of its own in',
        '    // MSL: "level(2.0f)", "bias(0.5f)", "gradient2d(dx, dy)".',
        '',
        '    /// <summary>How a texture is read: filtering and addressing. SamplerState in HLSL, sampler in GLSL and in MSL.</summary>',
        '    [Hlsl("SamplerState"), Glsl("sampler"), Msl("sampler")]',
        '    public struct SamplerState',
        '    {',
        '    }'
    )) { $textures.Add($line) }

# One method of a texture. $hlsl is the method of HLSL and what HLSL says of its versions, $glsl and
# $msl the expressions of GLSL and of MSL, $glslMore what GLSL says of its versions.
function TextureMethod([string]$texture, [string]$return, [string]$name, [string]$hlslMore, [string]$glsl, [string]$glslMore, [string]$msl, [string]$parameters, [string]$summary) {
    if ($summary) {
        $textures.Add('')
        $textures.Add("        /// <summary>$summary</summary>")
    }
    $textures.Add('#if CS2X_SHADER')
    $textures.Add("        [$(Attributes @($name, $glsl, $msl) $hlslMore $glslMore)] public extern $return $name($parameters);")
    $textures.Add('#else')
    $textures.Add("        public $return $name($parameters) { throw new System.NotSupportedException(`"A texture cannot be read on the CPU.`"); }")
    $textures.Add('#endif')
    P $return $msl $parameters 'function' $null $texture
}

# The extensions of the target that give a method to the versions of GLSL without it.
function Extensions([string[]]$names) {
    return (@(GlslSince $bitsVersion) + @($names | Where-Object { $_ } | ForEach-Object { "GlslExtension(`"$_`")" })) -join ', '
}

# MSL: the place of a texture of layers is x, y and the number of the layer, which MSL takes apart:
# the number is rounded to the nearest layer, as the other shader languages read it.
$layer = 'uint(max(rint($2.z), 0.0f))'
# For each kind of texture:
#   Hlsl, Glsl, Msl   its type in each language, HlslMore and GlslMore what those say of their versions
#   Versioned         whether the methods of HLSL say their own versions (a texture of layers is of
#                     HLSL 4.0 as a whole, and its struct says so)
#   Old               the function of GLSL before 1.30 and GLSL ES before 3.00 that reads the kind
#   Level, Grad, Fetch  the extensions of the target that give GLSL a level that is named, slopes that
#                     are given and one texel by its number in the versions without them
#   At                the place in MSL; Gradient the argument of MSL for slopes; Read one texel in MSL
$kindsOfTexture = @(
    @{ Name = 'Texture2D'; Hlsl = 'Texture2D'; Glsl = 'sampler2D'; Msl = 'texture2d<float>'; Versioned = $true
        Summary = 'A texture of two dimensions: Texture2D in HLSL, sampler2D in GLSL, texture2d&lt;float&gt; in MSL.'
        Place = 'Float2'; Slopes = 'Float2'; Old = 'texture2D'; Level = 'gles-texture-lod', 'opengl-texture-lod'; Grad = 'gles-texture-lod', 'opengl-texture-lod'
        At = '$2'; Gradient = 'gradient2d'
        Load = 'Int3'; Texel = 'texelFetch($t, $1.xy, $1.z)'; Fetch = , 'opengl-gpu-shader4'; Read = '$t.read(uint2($1.xy), uint($1.z))'; LoadSummary = 'Reads one texel without a sampler: x, y and the mip level.' },
    @{ Name = 'Texture3D'; Hlsl = 'Texture3D'; Glsl = 'sampler3D'; Msl = 'texture3d<float>'; Versioned = $true
        GlslMore = 'GlslVersion(110, 300), GlslExtension("gles-texture-3d")'
        Summary = 'A texture of three dimensions: Texture3D in HLSL, sampler3D in GLSL, which GLSL ES has from 3.00 on, texture3d&lt;float&gt; in MSL.'
        Place = 'Float3'; Slopes = 'Float3'; Old = 'texture3D'; Level = 'gles-texture-3d', 'opengl-texture-lod'; Grad = , 'opengl-texture-lod'
        At = '$2'; Gradient = 'gradient3d'
        Load = 'Int4'; Texel = 'texelFetch($t, $1.xyz, $1.w)'; Fetch = , 'opengl-gpu-shader4'; Read = '$t.read(uint3($1.xyz), uint($1.w))'; LoadSummary = 'Reads one texel without a sampler: x, y, z and the mip level.' },
    @{ Name = 'Texture2DArray'; Hlsl = 'Texture2DArray'; Glsl = 'sampler2DArray'; Msl = 'texture2d_array<float>'; Versioned = $false
        HlslMore = 'ShaderModel(4, 0)'; GlslMore = 'GlslVersion(130, 300)'
        Summary = 'Textures of one size that are one texture. The place that is read is x, y and the number of the texture. Texture2DArray in HLSL, which has it from 4.0 on, sampler2DArray in GLSL, which is of GLSL 1.30 and GLSL ES 3.00, texture2d_array&lt;float&gt; in MSL.'
        Place = 'Float3'; Slopes = 'Float2'; Old = $null; Level = @(); Grad = @()
        At = "`$2.xy, $layer"; Gradient = 'gradient2d'; GradSummary = 'The slopes are those of x and y: the number of the texture has none.'
        Load = 'Int4'; Texel = 'texelFetch($t, $1.xyz, $1.w)'; Fetch = @(); Read = '$t.read(uint2($1.xy), uint($1.z), uint($1.w))'; LoadSummary = 'Reads one texel without a sampler: x, y, the number of the texture and the mip level.' },
    @{ Name = 'TextureCube'; Hlsl = 'TextureCube'; Glsl = 'samplerCube'; Msl = 'texturecube<float>'; Versioned = $true
        Summary = 'The six sides of a cube: TextureCube in HLSL, samplerCube in GLSL, texturecube&lt;float&gt; in MSL.'
        Place = 'Float3'; Slopes = 'Float3'; Old = 'textureCube'; Level = 'gles-texture-lod', 'opengl-texture-lod'; Grad = 'gles-texture-lod', 'opengl-texture-lod'
        At = '$2'; Gradient = 'gradientcube' }
)
foreach ($kind in $kindsOfTexture) {
    $textures.Add('')
    $textures.Add("    /// <summary>$($kind.Summary)</summary>")
    $textures.Add("    [$(Attributes @($kind.Hlsl, $kind.Glsl, $kind.Msl) $kind.HlslMore $kind.GlslMore)]")
    $textures.Add("    public struct $($kind.Name)")
    $textures.Add('    {')
    $since = $kind.Versioned
    TextureMethod $kind.Msl 'Float4' 'Sample' '' 'texture($s, $2)' $(if ($kind.Old) { GlslBefore $bitsVersion "$($kind.Old)(`$s, `$2)" }) "`$t.sample(`$1, $($kind.At))" "SamplerState sampler, $($kind.Place) location"
    # A level that is named is of HLSL 3.0.
    TextureMethod $kind.Msl 'Float4' 'SampleLevel' $(if ($since) { Model '3, 0' }) 'textureLod($s, $2, $3)' (Extensions $kind.Level) "`$t.sample(`$1, $($kind.At), level(`$3))" "SamplerState sampler, $($kind.Place) location, float lod"
    TextureMethod $kind.Msl 'Float4' 'SampleBias' '' 'texture($s, $2, $3)' $(if ($kind.Old) { GlslBefore $bitsVersion "$($kind.Old)(`$s, `$2, `$3)" }) "`$t.sample(`$1, $($kind.At), bias(`$3))" "SamplerState sampler, $($kind.Place) location, float bias"
    # A pixel function of HLSL reads with slopes it gives from 2.a on, a vertex function from 4.0 on.
    TextureMethod $kind.Msl 'Float4' 'SampleGrad' $(if ($since) { 'PixelShaderModel(2, 0, "a"), VertexShaderModel(4, 0)' }) 'textureGrad($s, $2, $3, $4)' (Extensions $kind.Grad) "`$t.sample(`$1, $($kind.At), $($kind.Gradient)(`$3, `$4))" "SamplerState sampler, $($kind.Place) location, $($kind.Slopes) ddx, $($kind.Slopes) ddy" $kind.GradSummary
    # One texel by its number is of HLSL 4.0.
    if ($kind.Load) { TextureMethod $kind.Msl 'Float4' 'Load' $(if ($since) { Model '4, 0' }) $kind.Texel (Extensions $kind.Fetch) $kind.Read "$($kind.Load) location" $kind.LoadSummary }
    $textures.Add('    }')
}
Save 'Textures.cs' $textures

if ($ProbeFile) {
    $text = New-Object 'Collections.Generic.List[string]'
    $text.Add('// Written by Generate.ps1 -ProbeFile: every text CS2X.CoreLib.Shaders has for MSL, as a function.')
    $text.Add('#include <metal_stdlib>')
    $text.Add('using namespace metal;')
    $text.Add('#ifndef __METAL_VERSION__')
    $text.Add('#error __METAL_VERSION__ is not defined')
    $text.Add('#endif')
    foreach ($line in $script:probeLines) { $text.Add($line) }
    [IO.File]::WriteAllText($ProbeFile, (($text -join "`n") + "`n"), $encoding)
    '{0} functions in the probe' -f $script:probeCount
}

'{0} lines of vectors, {1} of matrices, {2} of functions, {3} of textures' -f $vectors.Count, $matrices.Count, $intrinsics.Count, $textures.Count
