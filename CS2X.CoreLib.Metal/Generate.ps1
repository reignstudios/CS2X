# Writes CS2X\Vectors.cs, CS2X\Matrices.cs, CS2X\Intrinsics.cs and CS2X\Textures.cs of
# CS2X.CoreLib.Metal.
#
# The vector types, the matrix types and the functions of a shader are the same few shapes many
# times over (a vector of four has 336 swizzles), so they are written by this script and not by
# hand. It is not part of the build: change it, run it (powershell -File Generate.ps1), and commit
# the files.
#
# The types and the functions have the names and the meaning they have in CS2X.CoreLib.HLSL and
# CS2X.CoreLib.GLSL (Float4, Float4x4, Lerp, Mul), so that the source of a shader is the same for
# the three languages. What differs is what each is in the Metal Shading Language (MSL), which its
# [Native] attribute says (CS2X.NativeAttribute).
#
# Every member is written twice. Under "#if CS2X_METAL" it is the declaration CS2X reads: extern,
# with what it is in MSL, since the compiler of MSL has the body. Under "#else" it is the same
# member with a C# body, for a build of these files with real .NET, where a shader can then be
# run and debugged on the CPU. CS2X always defines CS2X_METAL and never sees the bodies.
#
# With -ProbeFile <file> the script also writes a source of MSL with one function for every [Native]
# text of the library, each with arguments of the types of its member. Apple's compiler reads it
# ("xcrun metal -c"), so that every text is held to the compiler and not to memory. The file is
# no part of the library.

param([string]$ProbeFile)

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$encoding = New-Object Text.UTF8Encoding($false)

$kinds = @(
    @{ Name = 'Float'; Cs = 'float'; Msl = 'float'; One = '1f'; Zero = '0f'; MslOne = '1.0f'; MslZero = '0.0f' },
    @{ Name = 'Int'; Cs = 'int'; Msl = 'int'; One = '1'; Zero = '0'; MslOne = '1'; MslZero = '0' },
    @{ Name = 'UInt'; Cs = 'uint'; Msl = 'uint'; One = '1u'; Zero = '0u'; MslOne = '1u'; MslZero = '0u' },
    @{ Name = 'Bool'; Cs = 'bool'; Msl = 'bool'; One = 'true'; Zero = 'false'; MslOne = 'true'; MslZero = 'false' }
)
$components = 'X', 'Y', 'Z', 'W'

function Header {
    return @(
        '// Written by Generate.ps1. Do not edit: change the script and run it.',
        '//',
        '// CS2X_METAL is defined in every build CS2X makes: the members are then extern and stand for',
        '// what the Metal Shading Language has. Without it (a build with real .NET, to run a shader on',
        '// the CPU) the same members have C# bodies.',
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

# The first version of MSL that has something, where the oldest one this library is for does
# not: "2, 1" is MSL 2.1.
function Version([string]$version) {
    if ($version) { return ", MetalVersion($version)" }
    return ''
}

# The first version with integers of 64 bits a shader can compute with, and the first with the
# function that turns the bits of an integer around.
$longVersion = '2, 3'
$reverseVersion = '2, 1'

# The MSL type of a type of this library: "float3" for Float3, "float" for float. A matrix of
# three rows of four numbers, Float3x4, is "float4x3": MSL names the columns first.
function G([string]$type) {
    if ($type -match '^Float([234])x([234])$') { return "float$($Matches[2])x$($Matches[1])" }
    if ($type -match '^Float([234])$') { return "float$($Matches[1])" }
    if ($type -match '^Int([234])$') { return "int$($Matches[1])" }
    if ($type -match '^UInt([234])$') { return "uint$($Matches[1])" }
    if ($type -match '^Bool([234])$') { return "bool$($Matches[1])" }
    if ($type -eq 'SamplerState') { return 'sampler' }
    return $type
}

# ---- The probe ----------------------------------------------------------------------------------

$script:probeLines = New-Object 'Collections.Generic.List[string]'
$script:probeCount = 0

# One function of the probe: what a [Native] text is at a call with arguments of these types.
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
        $type = G $words[-2]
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
    $result = G $return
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
    $lines.Add('#if CS2X_METAL')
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
function Constructor([string]$type, [string]$msl, [string]$scalar, [string]$kindName, [object[]]$parts) {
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
    Both "        [Native(`"$msl`")] public extern $type($list);" "        public $type($list) { $($assignments -join ' ') }"
    P $type $msl $list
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

# An operator: both forms of the member, and its function of the probe.
function Operator([string]$return, [string]$symbol, [string]$native, [string]$parameters, [string]$body) {
    Both "        [Native(`"$native`")] public static extern $return operator $symbol($parameters);" "        public static $return operator $symbol($parameters) { return $body; }"
    P $return $native $parameters 'operator'
}

$vectors = New-Object 'Collections.Generic.List[string]'
foreach ($line in (Header)) { $vectors.Add($line) }
$first = $true
foreach ($kind in $kinds) {
    foreach ($size in 2..4) {
        $type = "$($kind.Name)$size"
        $msl = "$($kind.Msl)$size"
        $scalar = $kind.Cs
        $name = $kind.Name
        if (-not $first) { $vectors.Add('') }
        $first = $false
        $vectors.Add("    /// <summary>The MSL type $msl.</summary>")
        $vectors.Add("    [Native(`"$msl`")]")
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
        Constructor $type $msl $scalar $name $each
        Both "        /// <summary>Every component is the value.</summary>" "        /// <summary>Every component is the value.</summary>"
        Both "        [Native(`"$msl`")] public extern $type($scalar value);" "        public $type($scalar value) { $(Each $size { param($c) "$c = value;" } ' ') }"
        P $type $msl "$scalar value"
        if ($size -eq 3) {
            Constructor $type $msl $scalar $name @(@('xy', 2), @('z', 1))
            Constructor $type $msl $scalar $name @(@('x', 1), @('yz', 2))
        }
        if ($size -eq 4) {
            Constructor $type $msl $scalar $name @(@('xyz', 3), @('w', 1))
            Constructor $type $msl $scalar $name @(@('x', 1), @('yzw', 3))
            Constructor $type $msl $scalar $name @(@('xy', 2), @('zw', 2))
            Constructor $type $msl $scalar $name @(@('xy', 2), @('z', 1), @('w', 1))
            Constructor $type $msl $scalar $name @(@('x', 1), @('yz', 2), @('w', 1))
            Constructor $type $msl $scalar $name @(@('x', 1), @('y', 1), @('zw', 2))
        }
        Gap

        foreach ($other in $kinds) {
            if ($other.Name -eq $kind.Name) { continue }
            $from = "$($other.Name)$size"
            $values = (0..($size - 1) | ForEach-Object { Convert $other $kind $components[$_] }) -join ', '
            # A number as a bool is whether it is not zero, and a bool as a number is one or zero: MSL
            # converts between vectors of numbers, and these two are written out.
            $native = if ($name -eq 'Bool') { "(`$1 != $($other.Msl)$size($($other.MslZero)))" } elseif ($other.Name -eq 'Bool') { "select($msl($($kind.MslZero)), $msl($($kind.MslOne)), `$1)" } else { $msl }
            Both "        [Native(`"$native`")] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($values); }"
            P $type $native "$from value"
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
                # MSL has no % of floats: what C# computes is the rest of a division that is cut off, which is
                # fmod. Of its % of integers MSL says that the result is undefined where one of them is
                # negative, so for signed integers the rest is written with the division.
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
                Operator $type $operator $vv "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator right.$c" }))"
                Operator $type $operator $vs "$type left, $scalar right" "new $type($(Each $size { param($c) "left.$c $operator right" }))"
                Operator $type $operator $sv "$scalar left, $type right" "new $type($(Each $size { param($c) "left $operator right.$c" }))"
            }
            if ($name -ne 'UInt') {
                Operator $type '-' '-' "$type value" "new $type($(Each $size { param($c) "-value.$c" }))"
            }
            if ($name -ne 'Float') {
                foreach ($operator in '&', '|', '^') {
                    Operator $type $operator $operator "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator right.$c" }))"
                    Operator $type $operator $operator "$type left, $scalar right" "new $type($(Each $size { param($c) "left.$c $operator right" }))"
                    Operator $type $operator $operator "$scalar left, $type right" "new $type($(Each $size { param($c) "left $operator right.$c" }))"
                }
                Operator $type '~' '~' "$type value" "new $type($(Each $size { param($c) "~value.$c" }))"
                $count = if ($name -eq 'UInt') { '(int)right' } else { 'right' }
                foreach ($operator in '<<', '>>') {
                    Operator $type $operator $operator "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator $count.$c" }))"
                    Operator $type $operator $operator "$type left, int right" "new $type($(Each $size { param($c) "left.$c $operator right" }))"
                }
            }
            # A comparison of two vectors is a vector of bool in MSL, as it is here.
            foreach ($operator in '<', '>', '<=', '>=', '==', '!=') {
                Operator $bools $operator $operator "$type left, $type right" "new $bools($(Each $size { param($c) "left.$c $operator right.$c" }))"
                Operator $bools $operator "(`$1 $operator $msl(`$2))" "$type left, $scalar right" "new $bools($(Each $size { param($c) "left.$c $operator right" }))"
                Operator $bools $operator "($msl(`$1) $operator `$2)" "$scalar left, $type right" "new $bools($(Each $size { param($c) "left $operator right.$c" }))"
            }
        }
        else {
            foreach ($operator in '==', '!=') {
                Operator $type $operator $operator "$type left, $type right" "new $type($(Each $size { param($c) "left.$c $operator right.$c" }))"
            }
            Operator $type '!' '!' "$type value" "new $type($(Each $size { param($c) "!value.$c" }))"
            $and = '        /// <summary>Each component of one and the same of the other. Both sides are computed.</summary>'
            Both $and $and
            Operator $type '&' '&&' "$type left, $type right" "new $type($(Each $size { param($c) "left.$c && right.$c" }))"
            $or = '        /// <summary>Each component of one or the same of the other. Both sides are computed.</summary>'
            Both $or $or
            Operator $type '|' '||' "$type left, $type right" "new $type($(Each $size { param($c) "left.$c || right.$c" }))"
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
        $msl = G $type
        $column = "float$rows"
        if (-not $first) { $matrices.Add('') }
        $first = $false
        $matrices.Add("    /// <summary>")
        $matrices.Add("    /// $rows rows of $columns numbers. In MSL it is the type ${msl}: the same matrix, which MSL names")
        $matrices.Add("    /// by its $columns columns of $rows numbers. A matrix of MSL is its columns (m[1] is the second column")
        $matrices.Add("    /// there), so a row, and a list of all numbers row by row, are written out for MSL.")
        $matrices.Add("    /// </summary>")
        $matrices.Add("    [Native(`"$msl`")]")
        $matrices.Add("    public struct $type")
        $matrices.Add('    {')
        foreach ($row in 1..$rows) {
            $names = @()
            foreach ($at in 1..$columns) { $names += "[Native(`"[$($at - 1)][$($row - 1)]`")] public float M$row$at;" }
            $matrices.Add('        ' + ($names -join ' '))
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
        Both "        [Native(`"$byColumns`")] public extern $type($cells);" "        public $type($cells) { $(Cells $rows $columns { param($cell) "$cell = $($cell.ToLowerInvariant());" } ' ') }"
        P $type $byColumns $cells
        $rowParameters = (1..$rows | ForEach-Object { "Float$columns row$_" }) -join ', '
        $summary = '        /// <summary>The matrix with these rows.</summary>'
        Both $summary $summary
        # The matrix whose columns are the rows, turned around.
        $ofRows = "transpose(float${rows}x${columns}($((1..$rows | ForEach-Object { '$' + $_ }) -join ', ')))"
        Both "        [Native(`"$ofRows`")] public extern $type($rowParameters);" "        public $type($rowParameters) { $(Cells $rows $columns { param($cell, $row, $at) "$cell = row$row.$($components[$at - 1]);" } ' ') }"
        P $type $ofRows $rowParameters
        $summary = '        /// <summary>Every number of the matrix is the value.</summary>'
        Both $summary $summary
        # One number as the argument of a matrix of MSL is the matrix with it on the diagonal.
        $everywhere = Columns { "$column(`$1)" }
        Both "        [Native(`"$everywhere`")] public extern $type(float value);" "        public $type(float value) { $(Cells $rows $columns { param($cell) "$cell = value;" } ' ') }"
        P $type $everywhere 'float value'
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
                Both "        [Native(`"$smaller`")] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($(Cells $rows $columns { param($cell) "value.$cell" })); }"
                P $type $smaller "$from value"
            }
        }
        $summary = '        /// <summary>A row of the matrix.</summary>'
        Both $summary $summary
        $reads = (1..$rows | ForEach-Object { $row = $_; "case $($row - 1): return new Float$columns($((1..$columns | ForEach-Object { "M$row$_" }) -join ', '));" }) -join ' '
        $writes = (1..$rows | ForEach-Object { $row = $_; "case $($row - 1): $((1..$columns | ForEach-Object { "M$row$_ = value.$($components[$_ - 1]);" }) -join ' ') break;" }) -join ' '
        Both "        [Native(`"row`")] public extern Float$columns this[int row] { get; set; }" "        public Float$columns this[int row]"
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
            # MSL adds and subtracts two matrices and multiplies a matrix by a number. Everything else it has
            # no operator for ("*" of two matrices is the matrix product), so it is written column by column.
            $ofTwo = if ($operator -in '+', '-') { $operator } else { Columns { param($at) "`$1[$at] $operator `$2[$at]" } }
            $withNumber = if ($operator -eq '*') { $operator } else { Columns { param($at) "`$1[$at] $operator `$2" } }
            $numberWith = if ($operator -eq '*') { $operator } else { Columns { param($at) "`$1 $operator `$2[$at]" } }
            Operator $type $operator $ofTwo "$type left, $type right" "new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right.$cell" }))"
            Operator $type $operator $withNumber "$type left, float right" "new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right" }))"
            Operator $type $operator $numberWith "float left, $type right" "new $type($(Cells $rows $columns { param($cell) "left $operator right.$cell" }))"
        }
        Operator $type '-' (Columns { param($at) "-`$1[$at]" }) "$type value" "new $type($(Cells $rows $columns { param($cell) "-value.$cell" }))"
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

# One function. $native is what it is in MSL (CS2X.NativeAttribute): the name of a function, an
# expression of its arguments ($1, $2), or statements that each end with ";". $version is the
# first version of MSL that has it, where not every one does.
# $body is its C# body for a build with real .NET:
#   null             nothing a CPU can do (a derivative, a texture): the function throws
#   "{ ... }"        the body as it stands
#   anything else    the value of one component, where {name} is the parameter of that name, or
#                    its component when the parameter is a vector. With -Whole it is the value
#                    of the whole function and names its parameters as they are.
function Add([string]$return, [string]$name, [string]$native, [string]$parameters, [string]$version, [string]$body, [switch]$Whole) {
    $script:ext.Add("        [Native(`"$native`")$(Version $version)] public static extern $return $name($parameters);")
    P $return $native $parameters 'function' $version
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

# Where the function of MSL has another name than the one of HLSL, or MSL has none and the
# function is written with what it has, the comment of the group says so.
Group 'One value in, the same shape out. Abs is fabs, Frac is fract, Ddx and Ddy are dfdx and dfdy, Round is rint (a half goes to the even number); MSL has no degrees and no radians'
$unary = [ordered]@{
    Abs = 'fabs', 'MathF.Abs({x})'; Acos = 'acos', 'MathF.Acos({x})'; Asin = 'asin', 'MathF.Asin({x})'; Atan = 'atan', 'MathF.Atan({x})'
    Ceil = 'ceil', 'MathF.Ceiling({x})'; Cos = 'cos', 'MathF.Cos({x})'; Cosh = 'cosh', 'MathF.Cosh({x})'; Ddx = 'dfdx', $null; Ddy = 'dfdy', $null
    Degrees = '($1 * 57.29577951308232f)', '{x} * (180f / MathF.PI)'; Exp = 'exp', 'MathF.Exp({x})'; Exp2 = 'exp2', 'MathF.Pow(2f, {x})'; Floor = 'floor', 'MathF.Floor({x})'
    Frac = 'fract', '{x} - MathF.Floor({x})'; Fwidth = 'fwidth', $null; Log = 'log', 'MathF.Log({x})'; Log10 = 'log10', 'MathF.Log10({x})'
    Log2 = 'log2', 'MathF.Log2({x})'; Normalize = 'normalize', 'x / Length(x)'; Radians = '($1 * 0.017453292519943295f)', '{x} * (MathF.PI / 180f)'
    Round = 'rint', 'MathF.Round({x})'; Rsqrt = 'rsqrt', '1f / MathF.Sqrt({x})'; Saturate = 'saturate', 'MathF.Min(MathF.Max({x}, 0f), 1f)'
    Sign = 'sign', '{x} > 0f ? 1f : ({x} < 0f ? -1f : 0f)'; Sin = 'sin', 'MathF.Sin({x})'; Sinh = 'sinh', 'MathF.Sinh({x})'; Sqrt = 'sqrt', 'MathF.Sqrt({x})'
    Tan = 'tan', 'MathF.Tan({x})'; Tanh = 'tanh', 'MathF.Tanh({x})'; Trunc = 'trunc', 'MathF.Truncate({x})'
}
foreach ($name in $unary.Keys) {
    foreach ($type in $F) {
        if ($name -eq 'Normalize' -and $type -eq 'float') { continue }
        Add $type $name $unary[$name][0] "$type x" $null $unary[$name][1] -Whole:($name -eq 'Normalize')
    }
}
foreach ($type in $F) { Add $type 'Rcp' '(1.0f / $1)' "$type x" $null '1f / {x}' }
foreach ($type in $I) { Add $type 'Abs' 'abs' "$type x" $null 'Math.Abs({x})' }
# MSL has sign for floats only: an integer between -1 and 1 is its sign.
foreach ($type in $I) {
    $native = if ($type -eq 'int') { 'clamp($1, -1, 1)' } else { "clamp(`$1, $(G $type)(-1), $(G $type)(1))" }
    Add $type 'Sign' $native "$type x" $null 'Math.Sign({x})'
}

Group 'Two values. Fmod is fmod, the rest of a division that is cut off; MSL has ldexp with a whole exponent only'
foreach ($type in $F) { Add $type 'Atan2' 'atan2' "$type y, $type x" $null 'MathF.Atan2({y}, {x})' }
foreach ($type in $F) { Add $type 'Fmod' 'fmod' "$type x, $type y" $null '{x} % {y}' }
foreach ($type in $F) { Add $type 'Ldexp' '($1 * exp2($2))' "$type x, $type exponent" $null '{x} * MathF.Pow(2f, {exponent})' }
foreach ($type in $F) { Add $type 'Max' 'max' "$type x, $type y" $null 'MathF.Max({x}, {y})' }
foreach ($type in $F) { Add $type 'Min' 'min' "$type x, $type y" $null 'MathF.Min({x}, {y})' }
foreach ($type in $F) { Add $type 'Pow' 'pow' "$type x, $type y" $null 'MathF.Pow({x}, {y})' }
foreach ($type in $F) { Add $type 'Step' 'step' "$type y, $type x" $null '{x} >= {y} ? 1f : 0f' }
# A function of MSL takes its arguments in one type, so a number beside a vector is made a vector.
foreach ($type in $F[1..3]) {
    $v = G $type
    Add $type 'Fmod' "fmod(`$1, $v(`$2))" "$type x, float y" $null '{x} % {y}'
    Add $type 'Max' "max(`$1, $v(`$2))" "$type x, float y" $null 'MathF.Max({x}, {y})'
    Add $type 'Min' "min(`$1, $v(`$2))" "$type x, float y" $null 'MathF.Min({x}, {y})'
    Add $type 'Pow' "pow(`$1, $v(`$2))" "$type x, float y" $null 'MathF.Pow({x}, {y})'
    Add $type 'Step' "step($v(`$1), `$2)" "float y, $type x" $null '{x} >= {y} ? 1f : 0f'
}
foreach ($types in $I, $U) {
    foreach ($type in $types) {
        Add $type 'Max' 'max' "$type x, $type y" $null 'Math.Max({x}, {y})'
        Add $type 'Min' 'min' "$type x, $type y" $null 'Math.Min({x}, {y})'
    }
}
foreach ($type in $F[1..3]) { Add $type 'Reflect' 'reflect' "$type incident, $type normal" $null 'incident - normal * (2f * Dot(incident, normal))' -Whole }
foreach ($type in $F[1..3]) {
    Add $type 'Refract' 'refract' "$type incident, $type normal, float index" $null "{ float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new $type(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }"
}
Add 'Float3' 'Cross' 'cross' 'Float3 x, Float3 y' $null 'new Float3(x.Y * y.Z - x.Z * y.Y, x.Z * y.X - x.X * y.Z, x.X * y.Y - x.Y * y.X)' -Whole

Group 'Three values. Lerp is mix; MSL has no mad and no lit'
foreach ($type in $F) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" $null 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($type in $F[1..3]) { Add $type 'Clamp' "clamp(`$1, $(G $type)(`$2), $(G $type)(`$3))" "$type x, float min, float max" $null 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($types in $I, $U) {
    foreach ($type in $types) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" $null 'Math.Min(Math.Max({x}, {min}), {max})' }
}

foreach ($type in $F) { Add $type 'Lerp' 'mix' "$type x, $type y, $type s" $null '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F[1..3]) { Add $type 'Lerp' "mix(`$1, `$2, $(G $type)(`$3))" "$type x, $type y, float s" $null '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F) { Add $type 'SmoothStep' 'smoothstep' "$type min, $type max, $type x" $null 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F[1..3]) { Add $type 'SmoothStep' "smoothstep($(G $type)(`$1), $(G $type)(`$2), `$3)" "float min, float max, $type x" $null 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F) { Add $type 'Mad' '($1 * $2 + $3)' "$type m, $type a, $type b" $null '{m} * {a} + {b}' }
foreach ($type in $F[1..3]) { Add $type 'FaceForward' 'faceforward' "$type normal, $type incident, $type geometryNormal" $null 'Dot(incident, geometryNormal) < 0f ? normal : -normal' -Whole }
Add 'Float4' 'Lit' 'float4(1.0f, max(0.0f, $1), (($1 < 0.0f) || ($2 < 0.0f)) ? 0.0f : pow($2, $3), 1.0f)' 'float nDotL, float nDotH, float m' $null 'new Float4(1f, MathF.Max(0f, nDotL), (nDotL < 0f || nDotH < 0f) ? 0f : MathF.Pow(nDotH, m), 1f)' -Whole

Group 'A number out. length, distance and dot of MSL are for vectors of floats'
foreach ($type in $F) {
    $body = if ($type -eq 'float') { 'MathF.Abs(x)' } else { 'MathF.Sqrt(Dot(x, x))' }
    Add 'float' 'Length' $(if ($type -eq 'float') { 'fabs' } else { 'length' }) "$type x" $null $body -Whole
}
foreach ($type in $F) { Add 'float' 'Distance' $(if ($type -eq 'float') { 'fabs($1 - $2)' } else { 'distance' }) "$type x, $type y" $null 'Length(x - y)' -Whole }
foreach ($types in $F, $I[1..3]) {
    foreach ($type in $types) {
        $size = SizeOf $type
        $body = if ($size -eq 1) { 'x * y' } else { Each $size { param($c) "x.$c * y.$c" } ' + ' }
        $return = if ($type.StartsWith('Int')) { 'int' } else { 'float' }
        $native = if ($type.StartsWith('Int')) { '(' + (Each $size { param($c) "`$1.$($c.ToLowerInvariant()) * `$2.$($c.ToLowerInvariant())" } ' + ') + ')' } elseif ($size -eq 1) { '($1 * $2)' } else { 'dot' }
        Add $return 'Dot' $native "$type x, $type y" $null $body -Whole
    }
}

Group 'Tests. all and any of MSL take a vector of bool'
foreach ($types in $F, $I, $B) {
    $test = if ($types[0] -eq 'float') { ' != 0f' } elseif ($types[0] -eq 'int') { ' != 0' } else { '' }
    $zero = if ($types[0] -eq 'float') { '0.0f' } elseif ($types[0] -eq 'int') { '0' } else { $null }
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
            $set = if ($zero) { "(`$1 != $(G $type)($zero))" } else { '' }
            Add 'bool' 'All' $(if ($set) { "all$set" } else { 'all' }) "$type x" $null $all -Whole
            Add 'bool' 'Any' $(if ($set) { "any$set" } else { 'any' }) "$type x" $null $any -Whole
        }
    }
}
foreach ($index in 0..3) {
    Add $B[$index] 'IsNan' 'isnan' "$($F[$index]) x" $null 'float.IsNaN({x})'
    Add $B[$index] 'IsInf' 'isinf' "$($F[$index]) x" $null 'float.IsInfinity({x})'
}
foreach ($type in $F) {
    $below = if ($type -eq 'float') { '$1 < 0.0f' } else { "any(`$1 < $(G $type)(0.0f))" }
    # A statement, which a call of a method that returns nothing is: "if (x < 0.0f) discard_fragment();".
    Add 'void' 'Clip' "if ($below) discard_fragment()" "$type x"
}

Group 'More than one result'
foreach ($type in $F) { Add 'void' 'SinCos' '$2 = sin($1); $3 = cos($1);' "$type x, out $type s, out $type c" $null '{ s = Sin(x); c = Cos(x); }' }
foreach ($type in $F) { Add $type 'Modf' 'modf' "$type x, out $type integer" $null '{ integer = Trunc(x); return x - integer; }' }

Group 'Matrices. Mul is the matrix product; * multiplies number by number'
function Det3([string[]]$m) {
    # The cells of three rows, row by row.
    return "$($m[0]) * ($($m[4]) * $($m[8]) - $($m[5]) * $($m[7])) - $($m[1]) * ($($m[3]) * $($m[8]) - $($m[5]) * $($m[6])) + $($m[2]) * ($($m[3]) * $($m[7]) - $($m[4]) * $($m[6]))"
}
# A matrix of this library is the same matrix in MSL (Matrices.cs), so the product is the "*" of
# MSL, for two matrices and for a matrix and a vector alike.
$product = '($1 * $2)'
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
        Add "Float${columns}x${rows}" 'Transpose' 'transpose' "$matrix x" $null "new Float${columns}x${rows}($($transposed -join ', '))" -Whole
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
            Add 'float' 'Determinant' 'determinant' "$matrix x" $null $body -Whole
        }
    }
}

Group 'The bits of a number. as_type reads the bits of one type as another; CountBits is popcount; reverse_bits is of MSL 2.1; the highest and the lowest bit are found with clz and ctz'
foreach ($index in 0..3) {
    Add $F[$index] 'AsFloat' "as_type<$(G $F[$index])>" "$($I[$index]) x" $null 'BitConverter.Int32BitsToSingle({x})'
    Add $F[$index] 'AsFloat' "as_type<$(G $F[$index])>" "$($U[$index]) x" $null 'BitConverter.UInt32BitsToSingle({x})'
    Add $I[$index] 'AsInt' "as_type<$(G $I[$index])>" "$($F[$index]) x" $null 'BitConverter.SingleToInt32Bits({x})'
    Add $I[$index] 'AsInt' "as_type<$(G $I[$index])>" "$($U[$index]) x" $null 'unchecked((int){x})'
    Add $U[$index] 'AsUInt' "as_type<$(G $U[$index])>" "$($F[$index]) x" $null 'BitConverter.SingleToUInt32Bits({x})'
    Add $U[$index] 'AsUInt' "as_type<$(G $U[$index])>" "$($I[$index]) x" $null 'unchecked((uint){x})'
}
foreach ($type in $U) {
    $v = G $type
    Add $type 'CountBits' 'popcount' "$type x" $null '(uint)System.Numerics.BitOperations.PopCount({x})'
    Add $type 'ReverseBits' 'reverse_bits' "$type x" $reverseVersion
    # The number of the highest bit that is set, counted from the lowest, and all bits set for zero: clz of zero is 32.
    Add $type 'FirstBitHigh' $(if ($type -eq 'uint') { '(31u - clz($1))' } else { "($v(31u) - clz(`$1))" }) "$type x"
    # ctz of zero is 32, and no bit is found there.
    Add $type 'FirstBitLow' $(if ($type -eq 'uint') { '(($1 == 0u) ? 4294967295u : ctz($1))' } else { "select(ctz(`$1), $v(4294967295u), `$1 == $v(0u))" }) "$type x"
}
# Of a negative number the highest bit that is not set.
foreach ($type in $I) {
    $v = G $type
    Add $type 'FirstBitHigh' $(if ($type -eq 'int') { '(31 - clz(($1 < 0) ? (~$1) : $1))' } else { "($v(31) - clz(select(`$1, ~`$1, `$1 < $v(0))))" }) "$type x"
}

# long and ulong are the integers of 64 bits, which a shader computes with from MSL 2.3 on, as
# numbers only. An int with a uint is a long in C#, so "Max(i, u)" is the function of long here,
# as "i + u" is a long: the analyzer says that it needs MSL 2.3.
Group 'The 64-bit integers of MSL 2.3'
Add 'long' 'Abs' '(($1 < 0L) ? (-$1) : $1)' 'long x' $longVersion 'Math.Abs({x})'
Add 'int' 'Sign' '(int($1 > 0L) - int($1 < 0L))' 'long x' $longVersion 'Math.Sign({x})'
foreach ($type in 'long', 'ulong') {
    Add $type 'Max' '(($1 > $2) ? $1 : $2)' "$type x, $type y" $longVersion 'Math.Max({x}, {y})'
    Add $type 'Min' '(($1 < $2) ? $1 : $2)' "$type x, $type y" $longVersion 'Math.Min({x}, {y})'
    Add $type 'Clamp' '(($1 < $2) ? $2 : (($1 > $3) ? $3 : $1))' "$type x, $type min, $type max" $longVersion 'Math.Min(Math.Max({x}, {min}), {max})'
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
        '    // Textures and samplers are written as they are in CS2X.CoreLib.HLSL: a texture, and a',
        '    // sampler that says how it is read. A field of a shader with one of these types is a texture',
        '    // or a sampler the program is given. MSL has both as well: a texture is read with its',
        '    // function "sample", which takes the sampler, and one texel is read with "read". How a',
        '    // texture is read beside its place (a level, a bias, slopes) is an argument of its own in',
        '    // MSL: "level(2.0f)", "bias(0.5f)", "gradient2d(dx, dy)".',
        '',
        '    /// <summary>How a texture is read: filtering and addressing.</summary>',
        '    [Native("sampler")]',
        '    public struct SamplerState',
        '    {',
        '    }'
    )) { $textures.Add($line) }

function TextureMethod([string]$texture, [string]$return, [string]$name, [string]$native, [string]$parameters, [string]$summary) {
    if ($summary) {
        $textures.Add('')
        $textures.Add("        /// <summary>$summary</summary>")
    }
    $textures.Add('#if CS2X_METAL')
    $textures.Add("        [Native(`"$native`")] public extern $return $name($parameters);")
    $textures.Add('#else')
    $textures.Add("        public $return $name($parameters) { throw new System.NotSupportedException(`"A texture cannot be read on the CPU.`"); }")
    $textures.Add('#endif')
    P $return $native $parameters 'function' $null $texture
}

# The place of a texture of layers is x, y and the number of the layer, which MSL takes apart: the
# number is rounded to the nearest layer, as the other shader languages read it.
$layer = 'uint(max(rint($2.z), 0.0f))'
$kindsOfTexture = @(
    @{ Name = 'Texture2D'; Msl = 'texture2d<float>'; Summary = 'In MSL a texture2d&lt;float&gt;.'; Place = 'Float2'; At = '$2'; Slopes = 'Float2'; Gradient = 'gradient2d'
        Load = 'Int3'; Read = '$t.read(uint2($1.xy), uint($1.z))'; LoadSummary = 'Reads one texel without a sampler: x, y and the mip level.' },
    @{ Name = 'Texture3D'; Msl = 'texture3d<float>'; Summary = 'In MSL a texture3d&lt;float&gt;.'; Place = 'Float3'; At = '$2'; Slopes = 'Float3'; Gradient = 'gradient3d'
        Load = 'Int4'; Read = '$t.read(uint3($1.xyz), uint($1.w))'; LoadSummary = 'Reads one texel without a sampler: x, y, z and the mip level.' },
    @{ Name = 'Texture2DArray'; Msl = 'texture2d_array<float>'; Summary = 'Textures of one size that are one texture: in MSL a texture2d_array&lt;float&gt;. The place that is read is x, y and the number of the texture.'
        Place = 'Float3'; At = "`$2.xy, $layer"; Slopes = 'Float2'; Gradient = 'gradient2d'; GradSummary = 'The slopes are those of x and y: the number of the texture has none.'
        Load = 'Int4'; Read = '$t.read(uint2($1.xy), uint($1.z), uint($1.w))'; LoadSummary = 'Reads one texel without a sampler: x, y, the number of the texture and the mip level.' },
    @{ Name = 'TextureCube'; Msl = 'texturecube<float>'; Summary = 'In MSL a texturecube&lt;float&gt;.'; Place = 'Float3'; At = '$2'; Slopes = 'Float3'; Gradient = 'gradientcube' }
)
foreach ($kind in $kindsOfTexture) {
    $textures.Add('')
    $textures.Add("    /// <summary>$($kind.Summary)</summary>")
    $textures.Add("    [Native(`"$($kind.Msl)`")]")
    $textures.Add("    public struct $($kind.Name)")
    $textures.Add('    {')
    TextureMethod $kind.Msl 'Float4' 'Sample' "`$t.sample(`$1, $($kind.At))" "SamplerState sampler, $($kind.Place) location"
    TextureMethod $kind.Msl 'Float4' 'SampleLevel' "`$t.sample(`$1, $($kind.At), level(`$3))" "SamplerState sampler, $($kind.Place) location, float lod"
    TextureMethod $kind.Msl 'Float4' 'SampleBias' "`$t.sample(`$1, $($kind.At), bias(`$3))" "SamplerState sampler, $($kind.Place) location, float bias"
    TextureMethod $kind.Msl 'Float4' 'SampleGrad' "`$t.sample(`$1, $($kind.At), $($kind.Gradient)(`$3, `$4))" "SamplerState sampler, $($kind.Place) location, $($kind.Slopes) ddx, $($kind.Slopes) ddy" $kind.GradSummary
    if ($kind.Load) { TextureMethod $kind.Msl 'Float4' 'Load' $kind.Read "$($kind.Load) location" $kind.LoadSummary }
    $textures.Add('    }')
}
Save 'Textures.cs' $textures

if ($ProbeFile) {
    $text = New-Object 'Collections.Generic.List[string]'
    $text.Add('// Written by Generate.ps1 -ProbeFile: every [Native] text of CS2X.CoreLib.Metal as a function.')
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
