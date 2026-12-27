# Writes CS2X\Vectors.cs, CS2X\Matrices.cs and CS2X\Intrinsics.cs of CS2X.CoreLib.GLSL.
#
# The vector types, the matrix types and the functions of a shader are the same few shapes many
# times over (a vector of four has 336 swizzles), so they are written by this script and not by
# hand. It is not part of the build: change it, run it (powershell -File Generate.ps1), and commit
# the files.
#
# The types and the functions have the names and the meaning they have in CS2X.CoreLib.HLSL
# (Float4, Float4x4, Lerp, Mul), so that the source of a shader is the same for both languages.
# What differs is what each is in GLSL, which its [Native] attribute says (CS2X.NativeAttribute).
#
# Every member is written twice. Under "#if CS2X_GLSL" it is the declaration CS2X reads: extern,
# with what it is in GLSL, since the compiler of GLSL has the body. Under "#else" it is the same
# member with a C# body, for a build of these files with real .NET, where a shader can then be
# run and debugged on the CPU. CS2X always defines CS2X_GLSL and never sees the bodies.

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$encoding = New-Object Text.UTF8Encoding($false)

$kinds = @(
    @{ Name = 'Float'; Cs = 'float'; Glsl = 'vec'; One = '1f'; Zero = '0f' },
    @{ Name = 'Int'; Cs = 'int'; Glsl = 'ivec'; One = '1'; Zero = '0' },
    @{ Name = 'UInt'; Cs = 'uint'; Glsl = 'uvec'; One = '1u'; Zero = '0u' },
    @{ Name = 'Bool'; Cs = 'bool'; Glsl = 'bvec'; One = 'true'; Zero = 'false' }
)
$components = 'X', 'Y', 'Z', 'W'

function Header {
    return @(
        '// Written by Generate.ps1. Do not edit: change the script and run it.',
        '//',
        '// CS2X_GLSL is defined in every build CS2X makes: the members are then extern and stand for',
        '// what GLSL has. Without it (a build with real .NET, to run a shader on the CPU) the same',
        '// members have C# bodies.',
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

# The first versions of GLSL that have something, where the oldest ones this library is for do
# not: "400, 310" is GLSL 4.00 and GLSL ES 3.10, and 0 a language without it.
function Version([string]$version) {
    if ($version) { return ", GlslVersion($version)" }
    return ''
}

# What something is in the versions before the ones named, where it is written another way there
# (CS2X.NativeBeforeAttribute): "130, 300" and a text are what GLSL before 1.30 and GLSL ES before
# 3.00 have for it.
function Before([string]$version, [string]$native) {
    if ($version) { return ", NativeBefore($version, `"$native`")" }
    return ''
}

# The first versions with unsigned integers, operators on the bits of an integer, and the
# functions that came with them (trunc, round, isnan, the functions of integers).
$bitsVersion = '130, 300'

# The functions an extension of the target gives to versions that do not have them
# (CS2X.GlslExtensionAttribute): the slopes, which GLSL ES 1.00 has by GL_OES_standard_derivatives.
$byExtension = @{ Ddx = 'gles-derivatives'; Ddy = 'gles-derivatives'; Fwidth = 'gles-derivatives' }

# The GLSL type of a type of this library: "vec3" for Float3, "float" for float.
function G([string]$type) {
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

# The two forms of the members of one type: what CS2X reads, and the C# bodies.
$script:ext = $null
$script:cpu = $null

function Both([string]$extern, [string]$body) {
    $script:ext.Add($extern)
    $script:cpu.Add($body)
}

function Gap {
    $script:ext.Add('')
    $script:cpu.Add('')
}

function Flush([Collections.Generic.List[string]]$lines) {
    $lines.Add('#if CS2X_GLSL')
    foreach ($line in $script:ext) { $lines.Add($line) }
    $lines.Add('#else')
    foreach ($line in $script:cpu) { $lines.Add($line) }
    $lines.Add('#endif')
}

# "f(X), f(Y), f(Z)" for the components of a vector of a size.
function Each([int]$size, [scriptblock]$of, [string]$separator = ', ') {
    return (0..($size - 1) | ForEach-Object { & $of $components[$_] }) -join $separator
}

# ---- Vectors ---------------------------------------------------------------------------------

# A constructor from parts: each part is a number or a smaller vector.
function Constructor([string]$type, [string]$glsl, [string]$scalar, [string]$kindName, [object[]]$parts) {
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
    Both "        [Native(`"$glsl`")] public extern $type($list);" "        public $type($list) { $($assignments -join ' ') }"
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
        $glsl = "$($kind.Glsl)$size"
        $scalar = $kind.Cs
        $name = $kind.Name
        if (-not $first) { $vectors.Add('') }
        $first = $false
        $vectors.Add("    /// <summary>The GLSL type $glsl.</summary>")
        $vectors.Add("    [Native(`"$glsl`")$(if ($name -eq 'UInt') { Version $bitsVersion })]")
        $vectors.Add("    public struct $type")
        $vectors.Add('    {')
        foreach ($component in $components[0..($size - 1)]) {
            $vectors.Add("        [Native(`"$($component.ToLowerInvariant())`")] public $scalar $component;")
        }
        $vectors.Add('')
        $script:ext = New-Object 'Collections.Generic.List[string]'
        $script:cpu = New-Object 'Collections.Generic.List[string]'

        $each = @()
        foreach ($component in $components[0..($size - 1)]) { $each += , @($component.ToLowerInvariant(), 1) }
        Constructor $type $glsl $scalar $name $each
        Both "        /// <summary>Every component is the value.</summary>" "        /// <summary>Every component is the value.</summary>"
        Both "        [Native(`"$glsl`")] public extern $type($scalar value);" "        public $type($scalar value) { $(Each $size { param($c) "$c = value;" } ' ') }"
        if ($size -eq 3) {
            Constructor $type $glsl $scalar $name @(@('xy', 2), @('z', 1))
            Constructor $type $glsl $scalar $name @(@('x', 1), @('yz', 2))
        }
        if ($size -eq 4) {
            Constructor $type $glsl $scalar $name @(@('xyz', 3), @('w', 1))
            Constructor $type $glsl $scalar $name @(@('x', 1), @('yzw', 3))
            Constructor $type $glsl $scalar $name @(@('xy', 2), @('zw', 2))
            Constructor $type $glsl $scalar $name @(@('xy', 2), @('z', 1), @('w', 1))
            Constructor $type $glsl $scalar $name @(@('x', 1), @('yz', 2), @('w', 1))
            Constructor $type $glsl $scalar $name @(@('x', 1), @('y', 1), @('zw', 2))
        }
        Gap

        foreach ($other in $kinds) {
            if ($other.Name -eq $kind.Name) { continue }
            $from = "$($other.Name)$size"
            $values = (0..($size - 1) | ForEach-Object { Convert $other $kind $components[$_] }) -join ', '
            Both "        [Native(`"$glsl`")] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($values); }"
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
                # GLSL has no % of floats: what C# computes is the rest of a division that is cut off. Its % of
                # integers says nothing of a negative number, and has the sign of the divisor where it is
                # compiled for Vulkan, so the rest is written out for them as well.
                $both = if ($operator -ne '%') { $operator } elseif ($name -eq 'Float') { '($1 - $2 * trunc($1 / $2))' } elseif ($name -eq 'Int') { '($1 - $2 * ($1 / $2))' } else { $operator }
                # GLSL has trunc from 1.30 on and GLSL ES from 3.00 on: before them what is cut off is what is rounded down of the size, with the sign.
                $old = if ($operator -eq '%' -and $name -eq 'Float') { Before $bitsVersion '($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))' } else { '' }
                Both "        [Native(`"$both`")$old] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator right.$c" })); }"
                Both "        [Native(`"$both`")$old] public static extern $type operator $operator($type left, $scalar right);" "        public static $type operator $operator($type left, $scalar right) { return new $type($(Each $size { param($c) "left.$c $operator right" })); }"
                Both "        [Native(`"$both`")$old] public static extern $type operator $operator($scalar left, $type right);" "        public static $type operator $operator($scalar left, $type right) { return new $type($(Each $size { param($c) "left $operator right.$c" })); }"
            }
            if ($name -ne 'UInt') {
                Both "        [Native(`"-`")] public static extern $type operator -($type value);" "        public static $type operator -($type value) { return new $type($(Each $size { param($c) "-value.$c" })); }"
            }
            if ($name -ne 'Float') {
                # The operators on the bits of an integer are of GLSL 1.30 and GLSL ES 3.00.
                $bitwise = Version $bitsVersion
                foreach ($operator in '&', '|', '^') {
                    Both "        [Native(`"$operator`")$bitwise] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator right.$c" })); }"
                    Both "        [Native(`"$operator`")$bitwise] public static extern $type operator $operator($type left, $scalar right);" "        public static $type operator $operator($type left, $scalar right) { return new $type($(Each $size { param($c) "left.$c $operator right" })); }"
                    Both "        [Native(`"$operator`")$bitwise] public static extern $type operator $operator($scalar left, $type right);" "        public static $type operator $operator($scalar left, $type right) { return new $type($(Each $size { param($c) "left $operator right.$c" })); }"
                }
                Both "        [Native(`"~`")$bitwise] public static extern $type operator ~($type value);" "        public static $type operator ~($type value) { return new $type($(Each $size { param($c) "~value.$c" })); }"
                $count = if ($name -eq 'UInt') { '(int)right' } else { 'right' }
                foreach ($operator in '<<', '>>') {
                    Both "        [Native(`"$operator`")$bitwise] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator $count.$c" })); }"
                    Both "        [Native(`"$operator`")$bitwise] public static extern $type operator $operator($type left, int right);" "        public static $type operator $operator($type left, int right) { return new $type($(Each $size { param($c) "left.$c $operator right" })); }"
                }
            }
            # A comparison of two vectors is a function in GLSL, and it takes two vectors.
            $compare = [ordered]@{ '<' = 'lessThan'; '>' = 'greaterThan'; '<=' = 'lessThanEqual'; '>=' = 'greaterThanEqual'; '==' = 'equal'; '!=' = 'notEqual' }
            foreach ($operator in $compare.Keys) {
                $function = $compare[$operator]
                Both "        [Native(`"$function`")] public static extern $bools operator $operator($type left, $type right);" "        public static $bools operator $operator($type left, $type right) { return new $bools($(Each $size { param($c) "left.$c $operator right.$c" })); }"
                Both "        [Native(`"$function(`$1, $glsl(`$2))`")] public static extern $bools operator $operator($type left, $scalar right);" "        public static $bools operator $operator($type left, $scalar right) { return new $bools($(Each $size { param($c) "left.$c $operator right" })); }"
                Both "        [Native(`"$function($glsl(`$1), `$2)`")] public static extern $bools operator $operator($scalar left, $type right);" "        public static $bools operator $operator($scalar left, $type right) { return new $bools($(Each $size { param($c) "left $operator right.$c" })); }"
            }
        }
        else {
            $compare = [ordered]@{ '==' = 'equal'; '!=' = 'notEqual' }
            foreach ($operator in $compare.Keys) {
                Both "        [Native(`"$($compare[$operator])`")] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator right.$c" })); }"
            }
            Both "        [Native(`"not`")] public static extern $type operator !($type value);" "        public static $type operator !($type value) { return new $type($(Each $size { param($c) "!value.$c" })); }"
            $and = '        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>'
            Both $and $and
            Both "        [Native(`"$glsl($(Each $size { param($c) "`$1.$($c.ToLowerInvariant()) && `$2.$($c.ToLowerInvariant())" }))`")] public static extern $type operator &($type left, $type right);" "        public static $type operator &($type left, $type right) { return new $type($(Each $size { param($c) "left.$c && right.$c" })); }"
            $or = '        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>'
            Both $or $or
            Both "        [Native(`"$glsl($(Each $size { param($c) "`$1.$($c.ToLowerInvariant()) || `$2.$($c.ToLowerInvariant())" }))`")] public static extern $type operator |($type left, $type right);" "        public static $type operator |($type left, $type right) { return new $type($(Each $size { param($c) "left.$c || right.$c" })); }"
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
        $glsl = G $type
        if (-not $first) { $matrices.Add('') }
        $first = $false
        $matrices.Add("    /// <summary>")
        $matrices.Add("    /// $rows rows of $columns numbers. In GLSL it is the type ${glsl}, whose $rows columns are these rows:")
        $matrices.Add("    /// GLSL counts a matrix by columns, and written that way a row, a cell and a list of all")
        $matrices.Add("    /// numbers are in GLSL what they are here (m[1], the second row, is m[1] there).")
        $matrices.Add("    /// </summary>")
        # A matrix that is not square is of GLSL 1.20 and GLSL ES 3.00.
        $matrices.Add("    [Native(`"$glsl`")$(if ($rows -ne $columns) { Version '120, 300' })]")
        $matrices.Add("    public struct $type")
        $matrices.Add('    {')
        foreach ($row in 1..$rows) {
            $names = @()
            foreach ($column in 1..$columns) { $names += "[Native(`"[$($row - 1)][$($column - 1)]`")] public float M$row$column;" }
            $matrices.Add('        ' + ($names -join ' '))
        }
        $matrices.Add('')
        $script:ext = New-Object 'Collections.Generic.List[string]'
        $script:cpu = New-Object 'Collections.Generic.List[string]'

        $cells = Cells $rows $columns { param($cell) "float $($cell.ToLowerInvariant())" }
        Both "        [Native(`"$glsl`")] public extern $type($cells);" "        public $type($cells) { $(Cells $rows $columns { param($cell) "$cell = $($cell.ToLowerInvariant());" } ' ') }"
        $rowParameters = (1..$rows | ForEach-Object { "Float$columns row$_" }) -join ', '
        $summary = '        /// <summary>The matrix with these rows.</summary>'
        Both $summary $summary
        Both "        [Native(`"$glsl`")] public extern $type($rowParameters);" "        public $type($rowParameters) { $(Cells $rows $columns { param($cell, $row, $column) "$cell = row$row.$($components[$column - 1]);" } ' ') }"
        $summary = '        /// <summary>Every number of the matrix is the value.</summary>'
        Both $summary $summary
        # One number as the argument of a matrix of GLSL is the matrix with it on the diagonal.
        $everywhere = (1..$rows | ForEach-Object { "vec$columns(`$1)" }) -join ', '
        Both "        [Native(`"$glsl($everywhere)`")] public extern $type(float value);" "        public $type(float value) { $(Cells $rows $columns { param($cell) "$cell = value;" } ' ') }"
        Gap
        foreach ($otherRows in $rows..4) {
            foreach ($otherColumns in $columns..4) {
                if ($otherRows -eq $rows -and $otherColumns -eq $columns) { continue }
                $summary = "        /// <summary>The first $rows rows and $columns columns of the matrix.</summary>"
                Both $summary $summary
                $from = "Float${otherRows}x${otherColumns}"
                # A matrix made of a matrix is of GLSL 1.20; every GLSL ES has it.
                Both "        [Native(`"$glsl`")$(Version '120, 100')] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($(Cells $rows $columns { param($cell) "value.$cell" })); }"
            }
        }
        $summary = '        /// <summary>A row of the matrix.</summary>'
        Both $summary $summary
        $reads = (1..$rows | ForEach-Object { $row = $_; "case $($row - 1): return new Float$columns($((1..$columns | ForEach-Object { "M$row$_" }) -join ', '));" }) -join ' '
        $writes = (1..$rows | ForEach-Object { $row = $_; "case $($row - 1): $((1..$columns | ForEach-Object { "M$row$_ = value.$($components[$_ - 1]);" }) -join ' ') break;" }) -join ' '
        Both "        [Native(`"[]`")] public extern Float$columns this[int row] { get; set; }" "        public Float$columns this[int row]"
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
            $ofTwo = if ($operator -eq '*') { 'matrixCompMult' } else { $operator }
            Both "        [Native(`"$ofTwo`")] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right.$cell" })); }"
            Both "        [Native(`"$operator`")] public static extern $type operator $operator($type left, float right);" "        public static $type operator $operator($type left, float right) { return new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right" })); }"
            Both "        [Native(`"$operator`")] public static extern $type operator $operator(float left, $type right);" "        public static $type operator $operator(float left, $type right) { return new $type($(Cells $rows $columns { param($cell) "left $operator right.$cell" })); }"
        }
        Both "        [Native(`"-`")] public static extern $type operator -($type value);" "        public static $type operator -($type value) { return new $type($(Cells $rows $columns { param($cell) "-value.$cell" })); }"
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
    if ($script:group) { Gap }
    $script:group = $true
    Both "        // ---- $title" "        // ---- $title"
}

function SizeOf([string]$type) {
    if ($type -match '^(Float|Int|UInt|Bool)([234])$') { return [int]$Matches[2] }
    return 1
}

# One function. $native is what it is in GLSL (CS2X.NativeAttribute): the name of a function, an
# expression of its arguments ($1, $2), or statements that each end with ";". $version is the first versions of
# GLSL that have it, where not every one does.
# $body is its C# body for a build with real .NET:
#   null             nothing a CPU can do (a derivative, a texture): the function throws
#   "{ ... }"        the body as it stands
#   anything else    the value of one component, where {name} is the parameter of that name, or
#                    its component when the parameter is a vector. With -Whole it is the value
#                    of the whole function and names its parameters as they are.
function Add([string]$return, [string]$name, [string]$native, [string]$parameters, [string]$version, [string]$body, [switch]$Whole, [string]$Old) {
    # -Old is what the function is before the versions of $bitsVersion, where it is written another way there.
    $attributes = if ($Old) { "Native(`"$native`")$(Before $bitsVersion $Old)" } else { "Native(`"$native`")$(Version $version)" }
    # An extension of the target that gives the function to versions without it (CS2X.GlslExtensionAttribute).
    if ($script:byExtension.ContainsKey($name)) { $attributes += ", GlslExtension(`"$($script:byExtension[$name])`")" }
    $script:ext.Add("        [$attributes] public static extern $return $name($parameters);")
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

# Where the function of GLSL has another name than the one of HLSL, or GLSL has none and the
# function is written with what it has, the comment of the group says so.
Group 'One value in, the same shape out. Frac is fract, Rsqrt is inversesqrt, Ddx and Ddy are dFdx and dFdy; GLSL has no log10 and no saturate'
$unary = [ordered]@{
    Abs = 'abs', 'MathF.Abs({x})'; Acos = 'acos', 'MathF.Acos({x})'; Asin = 'asin', 'MathF.Asin({x})'; Atan = 'atan', 'MathF.Atan({x})'
    Ceil = 'ceil', 'MathF.Ceiling({x})'; Cos = 'cos', 'MathF.Cos({x})'; Cosh = 'cosh', 'MathF.Cosh({x})'; Ddx = 'dFdx', $null; Ddy = 'dFdy', $null
    Degrees = 'degrees', '{x} * (180f / MathF.PI)'; Exp = 'exp', 'MathF.Exp({x})'; Exp2 = 'exp2', 'MathF.Pow(2f, {x})'; Floor = 'floor', 'MathF.Floor({x})'
    Frac = 'fract', '{x} - MathF.Floor({x})'; Fwidth = 'fwidth', $null; Log = 'log', 'MathF.Log({x})'; Log10 = '(log($1) * 0.4342944819032518)', 'MathF.Log10({x})'
    Log2 = 'log2', 'MathF.Log2({x})'; Normalize = 'normalize', 'x / Length(x)'; Radians = 'radians', '{x} * (MathF.PI / 180f)'
    Round = 'round', 'MathF.Round({x})'; Rsqrt = 'inversesqrt', '1f / MathF.Sqrt({x})'; Saturate = 'clamp($1, 0.0, 1.0)', 'MathF.Min(MathF.Max({x}, 0f), 1f)'
    Sign = 'sign', '{x} > 0f ? 1f : ({x} < 0f ? -1f : 0f)'; Sin = 'sin', 'MathF.Sin({x})'; Sinh = 'sinh', 'MathF.Sinh({x})'; Sqrt = 'sqrt', 'MathF.Sqrt({x})'
    Tan = 'tan', 'MathF.Tan({x})'; Tanh = 'tanh', 'MathF.Tanh({x})'; Trunc = 'trunc', 'MathF.Truncate({x})'
}
# The functions not every version has: the hyperbolic ones, round and trunc are of GLSL 1.30 and
# GLSL ES 3.00, and GLSL ES has the slopes (dFdx, dFdy, fwidth) from 3.00 on.
$unarySince = @{ Cosh = $bitsVersion; Sinh = $bitsVersion; Tanh = $bitsVersion; Round = $bitsVersion; Trunc = $bitsVersion; Ddx = '110, 300'; Ddy = '110, 300'; Fwidth = '110, 300' }
foreach ($name in $unary.Keys) {
    foreach ($type in $F) {
        if ($name -eq 'Normalize' -and $type -eq 'float') { continue }
        Add $type $name $unary[$name][0] "$type x" $unarySince[$name] $unary[$name][1] -Whole:($name -eq 'Normalize')
    }
}
foreach ($type in $F) { Add $type 'Rcp' '(1.0 / $1)' "$type x" $null '1f / {x}' }
foreach ($type in $I) { Add $type 'Abs' 'abs' "$type x" $bitsVersion 'Math.Abs({x})' }
foreach ($type in $I) { Add $type 'Sign' 'sign' "$type x" $bitsVersion 'Math.Sign({x})' }

Group 'Two values. Atan2 is atan of two values; Fmod is the rest of a division that is cut off, where mod of GLSL rounds down; GLSL has no ldexp of a float'
$fmod = '($1 - $2 * trunc($1 / $2))'
$fmodOld = '($1 - $2 * (sign($1 / $2) * floor(abs($1 / $2))))'
foreach ($type in $F) { Add $type 'Atan2' 'atan($1, $2)' "$type y, $type x" $null 'MathF.Atan2({y}, {x})' }
foreach ($type in $F) { Add $type 'Fmod' $fmod "$type x, $type y" $null '{x} % {y}' -Old $fmodOld }
foreach ($type in $F) { Add $type 'Ldexp' '($1 * exp2($2))' "$type x, $type exponent" $null '{x} * MathF.Pow(2f, {exponent})' }
foreach ($type in $F) { Add $type 'Max' 'max' "$type x, $type y" $null 'MathF.Max({x}, {y})' }
foreach ($type in $F) { Add $type 'Min' 'min' "$type x, $type y" $null 'MathF.Min({x}, {y})' }
foreach ($type in $F) { Add $type 'Pow' 'pow' "$type x, $type y" $null 'MathF.Pow({x}, {y})' }
foreach ($type in $F) { Add $type 'Step' 'step' "$type y, $type x" $null '{x} >= {y} ? 1f : 0f' }
foreach ($type in $F[1..3]) {
    Add $type 'Fmod' $fmod "$type x, float y" $null '{x} % {y}' -Old $fmodOld
    Add $type 'Max' 'max' "$type x, float y" $null 'MathF.Max({x}, {y})'
    Add $type 'Min' 'min' "$type x, float y" $null 'MathF.Min({x}, {y})'
    Add $type 'Pow' "pow(`$1, $(G $type)(`$2))" "$type x, float y" $null 'MathF.Pow({x}, {y})'
    Add $type 'Step' 'step' "float y, $type x" $null '{x} >= {y} ? 1f : 0f'
}
foreach ($types in $I, $U) {
    foreach ($type in $types) {
        Add $type 'Max' 'max' "$type x, $type y" $bitsVersion 'Math.Max({x}, {y})'
        Add $type 'Min' 'min' "$type x, $type y" $bitsVersion 'Math.Min({x}, {y})'
    }
}
foreach ($type in $F[1..3]) { Add $type 'Reflect' 'reflect' "$type incident, $type normal" $null 'incident - normal * (2f * Dot(incident, normal))' -Whole }
foreach ($type in $F[1..3]) {
    Add $type 'Refract' 'refract' "$type incident, $type normal, float index" $null "{ float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new $type(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }"
}
Add 'Float3' 'Cross' 'cross' 'Float3 x, Float3 y' $null 'new Float3(x.Y * y.Z - x.Z * y.Y, x.Z * y.X - x.X * y.Z, x.X * y.Y - x.Y * y.X)' -Whole

Group 'Three values. Lerp is mix; GLSL has no mad and no lit'
foreach ($type in $F) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" $null 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($type in $F[1..3]) { Add $type 'Clamp' 'clamp' "$type x, float min, float max" $null 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($types in $I, $U) {
    foreach ($type in $types) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" $bitsVersion 'Math.Min(Math.Max({x}, {min}), {max})' }
}

foreach ($type in $F) { Add $type 'Lerp' 'mix' "$type x, $type y, $type s" $null '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F[1..3]) { Add $type 'Lerp' 'mix' "$type x, $type y, float s" $null '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F) { Add $type 'SmoothStep' 'smoothstep' "$type min, $type max, $type x" $null 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F[1..3]) { Add $type 'SmoothStep' 'smoothstep' "float min, float max, $type x" $null 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F) { Add $type 'Mad' '($1 * $2 + $3)' "$type m, $type a, $type b" $null '{m} * {a} + {b}' }
foreach ($type in $F[1..3]) { Add $type 'FaceForward' 'faceforward' "$type normal, $type incident, $type geometryNormal" $null 'Dot(incident, geometryNormal) < 0f ? normal : -normal' -Whole }
Add 'Float4' 'Lit' 'vec4(1.0, max(0.0, $1), ($1 < 0.0 || $2 < 0.0) ? 0.0 : pow($2, $3), 1.0)' 'float nDotL, float nDotH, float m' $null 'new Float4(1f, MathF.Max(0f, nDotL), (nDotL < 0f || nDotH < 0f) ? 0f : MathF.Pow(nDotH, m), 1f)' -Whole

Group 'A number out. dot of GLSL is for floats'
foreach ($type in $F) {
    $body = if ($type -eq 'float') { 'MathF.Abs(x)' } else { 'MathF.Sqrt(Dot(x, x))' }
    Add 'float' 'Length' 'length' "$type x" $null $body -Whole
}
foreach ($type in $F) { Add 'float' 'Distance' 'distance' "$type x, $type y" $null 'Length(x - y)' -Whole }
foreach ($types in $F, $I[1..3]) {
    foreach ($type in $types) {
        $size = SizeOf $type
        $body = if ($size -eq 1) { 'x * y' } else { Each $size { param($c) "x.$c * y.$c" } ' + ' }
        $return = if ($type.StartsWith('Int')) { 'int' } else { 'float' }
        $native = if ($type.StartsWith('Int')) { '(' + (Each $size { param($c) "`$1.$($c.ToLowerInvariant()) * `$2.$($c.ToLowerInvariant())" } ' + ') + ')' } else { 'dot' }
        Add $return 'Dot' $native "$type x, $type y" $null $body -Whole
    }
}

Group 'Tests. all and any of GLSL take a vector of bool'
foreach ($types in $F, $I, $B) {
    $test = if ($types[0] -eq 'float') { ' != 0f' } elseif ($types[0] -eq 'int') { ' != 0' } else { '' }
    $zero = if ($types[0] -eq 'float') { '0.0' } elseif ($types[0] -eq 'int') { '0' } else { $null }
    foreach ($type in $types) {
        $size = SizeOf $type
        $all = if ($size -eq 1) { "x$test" } else { Each $size { param($c) "x.$c$test" } ' && ' }
        $any = if ($size -eq 1) { "x$test" } else { Each $size { param($c) "x.$c$test" } ' || ' }
        if ($size -eq 1) {
            $one = if ($zero) { "(`$1 != $zero)" } else { '$1' }
            Add 'bool' 'All' $one "$type x" $null $all -Whole
            Add 'bool' 'Any' $one "$type x" $null $any -Whole
        }
        else {
            $set = if ($zero) { "(notEqual(`$1, $(G $type)($zero)))" } else { '' }
            Add 'bool' 'All' "all$set" "$type x" $null $all -Whole
            Add 'bool' 'Any' "any$set" "$type x" $null $any -Whole
        }
    }
}
foreach ($index in 0..3) {
    Add $B[$index] 'IsNan' 'isnan' "$($F[$index]) x" $bitsVersion 'float.IsNaN({x})'
    Add $B[$index] 'IsInf' 'isinf' "$($F[$index]) x" $bitsVersion 'float.IsInfinity({x})'
}
foreach ($type in $F) {
    $below = if ($type -eq 'float') { '$1 < 0.0' } else { "any(lessThan(`$1, $(G $type)(0.0)))" }
    # A statement, which a call of a method that returns nothing is: "if (x < 0.0) discard;".
    Add 'void' 'Clip' "if ($below) discard" "$type x"
}

Group 'More than one result. GLSL has no sincos'
foreach ($type in $F) { Add 'void' 'SinCos' '$2 = sin($1); $3 = cos($1);' "$type x, out $type s, out $type c" $null '{ s = Sin(x); c = Cos(x); }' }
foreach ($type in $F) { Add $type 'Modf' 'modf' "$type x, out $type integer" $bitsVersion '{ integer = Trunc(x); return x - integer; }' }

Group 'Matrices. Mul is the matrix product; * multiplies number by number'
function Det3([string[]]$m) {
    # The cells of three rows, row by row.
    return "$($m[0]) * ($($m[4]) * $($m[8]) - $($m[5]) * $($m[7])) - $($m[1]) * ($($m[3]) * $($m[8]) - $($m[5]) * $($m[6])) + $($m[2]) * ($($m[3]) * $($m[7]) - $($m[4]) * $($m[6]))"
}
# A matrix of this library is in GLSL the matrix with its rows as columns (Matrices.cs), so the
# product "x times y" is there "y * x", for two matrices and for a matrix and a vector alike.
$product = '($2 * $1)'
foreach ($rows in 2..4) {
    foreach ($columns in 2..4) {
        $matrix = "Float${rows}x${columns}"
        $vectorTimes = (1..$columns | ForEach-Object { $column = $_; (1..$rows | ForEach-Object { "x.$($components[$_ - 1]) * y.M$_$column" }) -join ' + ' }) -join ', '
        Add "Float$columns" 'Mul' $product "Float$rows x, $matrix y" $null "new Float$columns($vectorTimes)" -Whole
        $timesVector = (1..$rows | ForEach-Object { $row = $_; (1..$columns | ForEach-Object { "x.M$row$_ * y.$($components[$_ - 1])" }) -join ' + ' }) -join ', '
        Add "Float$rows" 'Mul' $product "$matrix x, Float$columns y" $null "new Float$rows($timesVector)" -Whole
        foreach ($other in 2..4) {
            $cells = @()
            foreach ($row in 1..$rows) { foreach ($column in 1..$other) { $cells += ((1..$columns | ForEach-Object { "x.M$row$_ * y.M$_$column" }) -join ' + ') } }
            Add "Float${rows}x${other}" 'Mul' $product "$matrix x, Float${columns}x${other} y" $null "new Float${rows}x${other}($($cells -join ', '))" -Whole
        }
        $transposed = @()
        foreach ($column in 1..$columns) { foreach ($row in 1..$rows) { $transposed += "x.M$row$column" } }
        Add "Float${columns}x${rows}" 'Transpose' 'transpose' "$matrix x" '120, 300' "new Float${columns}x${rows}($($transposed -join ', '))" -Whole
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
            Add 'float' 'Determinant' 'determinant' "$matrix x" '150, 300' $body -Whole
        }
    }
}

Group 'The bits of a number. The bits of a float are of GLSL 3.30 and GLSL ES 3.00; the functions that count and find bits are of GLSL 4.00 and GLSL ES 3.10'
$floatBits = '330, 300'
foreach ($index in 0..3) {
    Add $F[$index] 'AsFloat' 'intBitsToFloat' "$($I[$index]) x" $floatBits 'BitConverter.Int32BitsToSingle({x})'
    Add $F[$index] 'AsFloat' 'uintBitsToFloat' "$($U[$index]) x" $floatBits 'BitConverter.UInt32BitsToSingle({x})'
    Add $I[$index] 'AsInt' 'floatBitsToInt' "$($F[$index]) x" $floatBits 'BitConverter.SingleToInt32Bits({x})'
    Add $I[$index] 'AsInt' (G $I[$index]) "$($U[$index]) x" $bitsVersion 'unchecked((int){x})'
    Add $U[$index] 'AsUInt' 'floatBitsToUint' "$($F[$index]) x" $floatBits 'BitConverter.SingleToUInt32Bits({x})'
    Add $U[$index] 'AsUInt' (G $U[$index]) "$($I[$index]) x" $bitsVersion 'unchecked((uint){x})'
}
$bits = '400, 310'
foreach ($type in $U) {
    # The functions of GLSL return an int for each number.
    Add $type 'CountBits' "$(G $type)(bitCount(`$1))" "$type x" $bits '(uint)System.Numerics.BitOperations.PopCount({x})'
    Add $type 'ReverseBits' 'bitfieldReverse' "$type x" $bits
    Add $type 'FirstBitHigh' "$(G $type)(findMSB(`$1))" "$type x" $bits
    Add $type 'FirstBitLow' "$(G $type)(findLSB(`$1))" "$type x" $bits
}
foreach ($type in $I) { Add $type 'FirstBitHigh' 'findMSB' "$type x" $bits }

$script:cpu.Add('')
$script:cpu.Add('        private static float SmoothStepOf(float min, float max, float x)')
$script:cpu.Add('        {')
$script:cpu.Add('            float t = MathF.Min(MathF.Max((x - min) / (max - min), 0f), 1f);')
$script:cpu.Add('            return t * t * (3f - 2f * t);')
$script:cpu.Add('        }')
Flush $intrinsics
$intrinsics.Add('    }')
Save 'Intrinsics.cs' $intrinsics

'{0} lines of vectors, {1} of matrices, {2} of functions' -f $vectors.Count, $matrices.Count, $intrinsics.Count
