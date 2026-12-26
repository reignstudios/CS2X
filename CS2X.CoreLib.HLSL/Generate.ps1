# Writes CS2X\Vectors.cs, CS2X\Matrices.cs and CS2X\Intrinsics.cs of CS2X.CoreLib.HLSL.
#
# The vector types, the matrix types and the functions of HLSL are the same few shapes many times
# over (a float4 has 336 swizzles), so they are written by this script and not by hand. It is not
# part of the build: change it, run it (powershell -File Generate.ps1), and commit the files.
#
# Every member is written twice. Under "#if CS2X_HLSL" it is the declaration CS2X reads: extern,
# with the HLSL name it stands for, since the HLSL compiler has the body. Under "#else" it is
# the same member with a C# body, for a build of these files with real .NET, where a shader can
# then be run and debugged on the CPU. CS2X always defines CS2X_HLSL and never sees the bodies.

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$encoding = New-Object Text.UTF8Encoding($false)

$kinds = @(
    @{ Name = 'Float'; Cs = 'float'; Hlsl = 'float'; Model = $null; One = '1f'; Zero = '0f' },
    @{ Name = 'Int'; Cs = 'int'; Hlsl = 'int'; Model = $null; One = '1'; Zero = '0' },
    @{ Name = 'UInt'; Cs = 'uint'; Hlsl = 'uint'; Model = '4, 0'; One = '1u'; Zero = '0u' },
    @{ Name = 'Bool'; Cs = 'bool'; Hlsl = 'bool'; Model = $null; One = 'true'; Zero = 'false' }
)
$components = 'X', 'Y', 'Z', 'W'

function Header {
    return @(
        '// Written by Generate.ps1. Do not edit: change the script and run it.',
        '//',
        '// CS2X_HLSL is defined in every build CS2X makes: the members are then extern and stand for',
        '// what HLSL has. Without it (a build with real .NET, to run a shader on the CPU) the same',
        '// members have C# bodies.',
        '',
        'using System;',
        '',
        '#pragma warning disable CS0660, CS0661 // == and != without Equals: these types compare as HLSL does',
        '',
        'namespace CS2X',
        '{'
    )
}

function Save([string]$name, [Collections.Generic.List[string]]$lines) {
    $lines.Add('}')
    [IO.File]::WriteAllText((Join-Path $here "CS2X\$name"), (($lines -join "`r`n") + "`r`n"), $encoding)
}

function Model([string]$model) {
    if ($model) { return ", ShaderModel($model)" }
    return ''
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
    $lines.Add('#if CS2X_HLSL')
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
function Constructor([string]$type, [string]$hlsl, [string]$scalar, [string]$kindName, [object[]]$parts) {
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
    Both "        [Native(`"$hlsl`")] public extern $type($list);" "        public $type($list) { $($assignments -join ' ') }"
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
        $scalar = $kind.Cs
        $name = $kind.Name
        if (-not $first) { $vectors.Add('') }
        $first = $false
        $vectors.Add("    /// <summary>The HLSL type $hlsl.</summary>")
        $vectors.Add("    [Native(`"$hlsl`")$(Model $kind.Model)]")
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
        Constructor $type $hlsl $scalar $name $each
        Both "        /// <summary>Every component is the value.</summary>" "        /// <summary>Every component is the value.</summary>"
        Both "        [Native(`"($hlsl)`")] public extern $type($scalar value);" "        public $type($scalar value) { $(Each $size { param($c) "$c = value;" } ' ') }"
        if ($size -eq 3) {
            Constructor $type $hlsl $scalar $name @(@('xy', 2), @('z', 1))
            Constructor $type $hlsl $scalar $name @(@('x', 1), @('yz', 2))
        }
        if ($size -eq 4) {
            Constructor $type $hlsl $scalar $name @(@('xyz', 3), @('w', 1))
            Constructor $type $hlsl $scalar $name @(@('x', 1), @('yzw', 3))
            Constructor $type $hlsl $scalar $name @(@('xy', 2), @('zw', 2))
            Constructor $type $hlsl $scalar $name @(@('xy', 2), @('z', 1), @('w', 1))
            Constructor $type $hlsl $scalar $name @(@('x', 1), @('yz', 2), @('w', 1))
            Constructor $type $hlsl $scalar $name @(@('x', 1), @('y', 1), @('zw', 2))
        }
        Gap

        foreach ($other in $kinds) {
            if ($other.Name -eq $kind.Name) { continue }
            # The struct already says so when it is this kind that needs the version.
            $model = if ($kind.Model) { $null } else { $other.Model }
            $from = "$($other.Name)$size"
            $values = (0..($size - 1) | ForEach-Object { Convert $other $kind $components[$_] }) -join ', '
            Both "        [Native(`"($hlsl)`")$(Model $model)] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($values); }"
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
                Both "        [Native(`"$operator`")] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator right.$c" })); }"
                Both "        [Native(`"$operator`")] public static extern $type operator $operator($type left, $scalar right);" "        public static $type operator $operator($type left, $scalar right) { return new $type($(Each $size { param($c) "left.$c $operator right" })); }"
                Both "        [Native(`"$operator`")] public static extern $type operator $operator($scalar left, $type right);" "        public static $type operator $operator($scalar left, $type right) { return new $type($(Each $size { param($c) "left $operator right.$c" })); }"
            }
            if ($name -ne 'UInt') {
                Both "        [Native(`"-`")] public static extern $type operator -($type value);" "        public static $type operator -($type value) { return new $type($(Each $size { param($c) "-value.$c" })); }"
            }
            if ($name -ne 'Float') {
                $bits = if ($kind.Model) { '' } else { ', ShaderModel(4, 0)' }
                foreach ($operator in '&', '|', '^') {
                    Both "        [Native(`"$operator`")$bits] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator right.$c" })); }"
                    Both "        [Native(`"$operator`")$bits] public static extern $type operator $operator($type left, $scalar right);" "        public static $type operator $operator($type left, $scalar right) { return new $type($(Each $size { param($c) "left.$c $operator right" })); }"
                    Both "        [Native(`"$operator`")$bits] public static extern $type operator $operator($scalar left, $type right);" "        public static $type operator $operator($scalar left, $type right) { return new $type($(Each $size { param($c) "left $operator right.$c" })); }"
                }
                Both "        [Native(`"~`")$bits] public static extern $type operator ~($type value);" "        public static $type operator ~($type value) { return new $type($(Each $size { param($c) "~value.$c" })); }"
                $count = if ($name -eq 'UInt') { '(int)right' } else { 'right' }
                foreach ($operator in '<<', '>>') {
                    Both "        [Native(`"$operator`")$bits] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator $count.$c" })); }"
                    Both "        [Native(`"$operator`")$bits] public static extern $type operator $operator($type left, int right);" "        public static $type operator $operator($type left, int right) { return new $type($(Each $size { param($c) "left.$c $operator right" })); }"
                }
            }
            foreach ($operator in '<', '>', '<=', '>=', '==', '!=') {
                Both "        [Native(`"$operator`")] public static extern $bools operator $operator($type left, $type right);" "        public static $bools operator $operator($type left, $type right) { return new $bools($(Each $size { param($c) "left.$c $operator right.$c" })); }"
                Both "        [Native(`"$operator`")] public static extern $bools operator $operator($type left, $scalar right);" "        public static $bools operator $operator($type left, $scalar right) { return new $bools($(Each $size { param($c) "left.$c $operator right" })); }"
                Both "        [Native(`"$operator`")] public static extern $bools operator $operator($scalar left, $type right);" "        public static $bools operator $operator($scalar left, $type right) { return new $bools($(Each $size { param($c) "left $operator right.$c" })); }"
            }
        }
        else {
            foreach ($operator in '==', '!=') {
                Both "        [Native(`"$operator`")] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Each $size { param($c) "left.$c $operator right.$c" })); }"
            }
            Both "        [Native(`"!`")] public static extern $type operator !($type value);" "        public static $type operator !($type value) { return new $type($(Each $size { param($c) "!value.$c" })); }"
            $and = '        /// <summary>The HLSL operator &amp;&amp; of two vectors: each component of one and the same of the other.</summary>'
            Both $and $and
            Both "        [Native(`"&&`")] public static extern $type operator &($type left, $type right);" "        public static $type operator &($type left, $type right) { return new $type($(Each $size { param($c) "left.$c && right.$c" })); }"
            $or = '        /// <summary>The HLSL operator || of two vectors: each component of one or the same of the other.</summary>'
            Both $or $or
            Both "        [Native(`"||`")] public static extern $type operator |($type left, $type right);" "        public static $type operator |($type left, $type right) { return new $type($(Each $size { param($c) "left.$c || right.$c" })); }"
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
        if (-not $first) { $matrices.Add('') }
        $first = $false
        $matrices.Add("    /// <summary>The HLSL type ${hlsl}: $rows rows of $columns numbers.</summary>")
        $matrices.Add("    [Native(`"$hlsl`")]")
        $matrices.Add("    public struct $type")
        $matrices.Add('    {')
        foreach ($row in 1..$rows) {
            $names = @()
            foreach ($column in 1..$columns) { $names += "[Native(`"_$row$column`")] public float M$row$column;" }
            $matrices.Add('        ' + ($names -join ' '))
        }
        $matrices.Add('')
        $script:ext = New-Object 'Collections.Generic.List[string]'
        $script:cpu = New-Object 'Collections.Generic.List[string]'

        $cells = Cells $rows $columns { param($cell) "float $($cell.ToLowerInvariant())" }
        Both "        [Native(`"$hlsl`")] public extern $type($cells);" "        public $type($cells) { $(Cells $rows $columns { param($cell) "$cell = $($cell.ToLowerInvariant());" } ' ') }"
        $rowParameters = (1..$rows | ForEach-Object { "Float$columns row$_" }) -join ', '
        $summary = '        /// <summary>The matrix with these rows.</summary>'
        Both $summary $summary
        Both "        [Native(`"$hlsl`")] public extern $type($rowParameters);" "        public $type($rowParameters) { $(Cells $rows $columns { param($cell, $row, $column) "$cell = row$row.$($components[$column - 1]);" } ' ') }"
        $summary = '        /// <summary>Every number of the matrix is the value.</summary>'
        Both $summary $summary
        Both "        [Native(`"($hlsl)`")] public extern $type(float value);" "        public $type(float value) { $(Cells $rows $columns { param($cell) "$cell = value;" } ' ') }"
        Gap
        foreach ($otherRows in $rows..4) {
            foreach ($otherColumns in $columns..4) {
                if ($otherRows -eq $rows -and $otherColumns -eq $columns) { continue }
                $summary = "        /// <summary>The first $rows rows and $columns columns of the matrix.</summary>"
                Both $summary $summary
                $from = "Float${otherRows}x${otherColumns}"
                Both "        [Native(`"($hlsl)`")] public static extern explicit operator $type($from value);" "        public static explicit operator $type($from value) { return new $type($(Cells $rows $columns { param($cell) "value.$cell" })); }"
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
            Both "        [Native(`"$operator`")] public static extern $type operator $operator($type left, $type right);" "        public static $type operator $operator($type left, $type right) { return new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right.$cell" })); }"
            Both "        [Native(`"$operator`")] public static extern $type operator $operator($type left, float right);" "        public static $type operator $operator($type left, float right) { return new $type($(Cells $rows $columns { param($cell) "left.$cell $operator right" })); }"
            Both "        [Native(`"$operator`")] public static extern $type operator $operator(float left, $type right);" "        public static $type operator $operator(float left, $type right) { return new $type($(Cells $rows $columns { param($cell) "left $operator right.$cell" })); }"
        }
        Both "        [Native(`"-`")] public static extern $type operator -($type value);" "        public static $type operator -($type value) { return new $type($(Cells $rows $columns { param($cell) "-value.$cell" })); }"
        Flush $matrices
        $matrices.Add('    }')
    }
}
Save 'Matrices.cs' $matrices

# ---- The functions of HLSL -------------------------------------------------------------------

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

# One function. $body is its C# body for a build with real .NET:
#   null             nothing a CPU can do (a derivative, a texture): the function throws
#   "{ ... }"        the body as it stands
#   anything else    the value of one component, where {name} is the parameter of that name, or
#                    its component when the parameter is a vector. With -Whole it is the value
#                    of the whole function and names its parameters as they are.
function Add([string]$return, [string]$name, [string]$native, [string]$parameters, [string]$model, [string]$body, [switch]$Whole, [string]$pixelModel) {
    $attributes = "Native(`"$native`")$(Model $model)"
    if (-not $pixelModel) { $pixelModel = Pixel $name }
    if ($pixelModel -and -not $model) { $attributes += ", PixelShaderModel($pixelModel)" }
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

# What a pixel shader of HLSL 1.1 to 1.4 cannot do, as its compiler says (fxc /LD, measured).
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

Group 'One value in, the same shape out'
$unary = [ordered]@{
    Abs = 'abs', 'MathF.Abs({x})'; Acos = 'acos', 'MathF.Acos({x})'; Asin = 'asin', 'MathF.Asin({x})'; Atan = 'atan', 'MathF.Atan({x})'
    Ceil = 'ceil', 'MathF.Ceiling({x})'; Cos = 'cos', 'MathF.Cos({x})'; Cosh = 'cosh', 'MathF.Cosh({x})'; Ddx = 'ddx', $null; Ddy = 'ddy', $null
    Degrees = 'degrees', '{x} * (180f / MathF.PI)'; Exp = 'exp', 'MathF.Exp({x})'; Exp2 = 'exp2', 'MathF.Pow(2f, {x})'; Floor = 'floor', 'MathF.Floor({x})'
    Frac = 'frac', '{x} - MathF.Floor({x})'; Fwidth = 'fwidth', $null; Log = 'log', 'MathF.Log({x})'; Log10 = 'log10', 'MathF.Log10({x})'
    Log2 = 'log2', 'MathF.Log2({x})'; Normalize = 'normalize', 'x / Length(x)'; Radians = 'radians', '{x} * (MathF.PI / 180f)'
    Round = 'round', 'MathF.Round({x})'; Rsqrt = 'rsqrt', '1f / MathF.Sqrt({x})'; Saturate = 'saturate', 'MathF.Min(MathF.Max({x}, 0f), 1f)'
    Sign = 'sign', '{x} > 0f ? 1f : ({x} < 0f ? -1f : 0f)'; Sin = 'sin', 'MathF.Sin({x})'; Sinh = 'sinh', 'MathF.Sinh({x})'; Sqrt = 'sqrt', 'MathF.Sqrt({x})'
    Tan = 'tan', 'MathF.Tan({x})'; Tanh = 'tanh', 'MathF.Tanh({x})'; Trunc = 'trunc', 'MathF.Truncate({x})'
}
foreach ($name in $unary.Keys) {
    foreach ($type in $F) {
        if ($name -eq 'Normalize' -and $type -eq 'float') { continue }
        Add $type $name $unary[$name][0] "$type x" $null $unary[$name][1] -Whole:($name -eq 'Normalize') -pixelModel (Pixel $name)
    }
}
foreach ($type in $F) { Add $type 'Rcp' 'rcp' "$type x" '5, 0' '1f / {x}' }
foreach ($type in $I) { Add $type 'Abs' 'abs' "$type x" $null 'Math.Abs({x})' }
foreach ($type in $I) { Add $type 'Sign' 'sign' "$type x" $null 'Math.Sign({x})' }

Group 'Two values'
foreach ($type in $F) { Add $type 'Atan2' 'atan2' "$type y, $type x" $null 'MathF.Atan2({y}, {x})' -pixelModel '2, 0' }
foreach ($type in $F) { Add $type 'Fmod' 'fmod' "$type x, $type y" $null '{x} % {y}' -pixelModel '2, 0' }
foreach ($type in $F) { Add $type 'Ldexp' 'ldexp' "$type x, $type exponent" $null '{x} * MathF.Pow(2f, {exponent})' -pixelModel '2, 0' }
foreach ($type in $F) { Add $type 'Max' 'max' "$type x, $type y" $null 'MathF.Max({x}, {y})' }
foreach ($type in $F) { Add $type 'Min' 'min' "$type x, $type y" $null 'MathF.Min({x}, {y})' }
foreach ($type in $F) { Add $type 'Pow' 'pow' "$type x, $type y" $null 'MathF.Pow({x}, {y})' -pixelModel '2, 0' }
foreach ($type in $F) { Add $type 'Step' 'step' "$type y, $type x" $null '{x} >= {y} ? 1f : 0f' }
foreach ($type in $F[1..3]) {
    Add $type 'Fmod' 'fmod' "$type x, float y" $null '{x} % {y}' -pixelModel '2, 0'
    Add $type 'Max' 'max' "$type x, float y" $null 'MathF.Max({x}, {y})'
    Add $type 'Min' 'min' "$type x, float y" $null 'MathF.Min({x}, {y})'
    Add $type 'Pow' 'pow' "$type x, float y" $null 'MathF.Pow({x}, {y})' -pixelModel '2, 0'
    Add $type 'Step' 'step' "float y, $type x" $null '{x} >= {y} ? 1f : 0f'
}
foreach ($types in $I, $U) {
    $model = if ($types[0] -eq 'uint') { '4, 0' } else { $null }
    foreach ($type in $types) {
        Add $type 'Max' 'max' "$type x, $type y" $model 'Math.Max({x}, {y})'
        Add $type 'Min' 'min' "$type x, $type y" $model 'Math.Min({x}, {y})'
    }
}
foreach ($type in $F[1..3]) { Add $type 'Reflect' 'reflect' "$type incident, $type normal" $null 'incident - normal * (2f * Dot(incident, normal))' -Whole }
foreach ($type in $F[1..3]) {
    Add $type 'Refract' 'refract' "$type incident, $type normal, float index" $null "{ float d = Dot(normal, incident); float k = 1f - index * index * (1f - d * d); return k < 0f ? new $type(0f) : incident * index - normal * (index * d + MathF.Sqrt(k)); }" -pixelModel '2, 0'
}
Add 'Float3' 'Cross' 'cross' 'Float3 x, Float3 y' $null 'new Float3(x.Y * y.Z - x.Z * y.Y, x.Z * y.X - x.X * y.Z, x.X * y.Y - x.Y * y.X)' -Whole

Group 'Three values'
foreach ($type in $F) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" $null 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($type in $F[1..3]) { Add $type 'Clamp' 'clamp' "$type x, float min, float max" $null 'MathF.Min(MathF.Max({x}, {min}), {max})' }
foreach ($types in $I, $U) {
    $model = if ($types[0] -eq 'uint') { '4, 0' } else { $null }
    foreach ($type in $types) { Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" $model 'Math.Min(Math.Max({x}, {min}), {max})' }
}

foreach ($type in $F) { Add $type 'Lerp' 'lerp' "$type x, $type y, $type s" $null '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F[1..3]) { Add $type 'Lerp' 'lerp' "$type x, $type y, float s" $null '{x} + ({y} - {x}) * {s}' }
foreach ($type in $F) { Add $type 'SmoothStep' 'smoothstep' "$type min, $type max, $type x" $null 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F[1..3]) { Add $type 'SmoothStep' 'smoothstep' "float min, float max, $type x" $null 'SmoothStepOf({min}, {max}, {x})' }
foreach ($type in $F) { Add $type 'Mad' 'mad' "$type m, $type a, $type b" '5, 0' '{m} * {a} + {b}' }
foreach ($type in $F[1..3]) { Add $type 'FaceForward' 'faceforward' "$type normal, $type incident, $type geometryNormal" $null 'Dot(incident, geometryNormal) < 0f ? normal : -normal' -Whole }
Add 'Float4' 'Lit' 'lit' 'float nDotL, float nDotH, float m' $null 'new Float4(1f, MathF.Max(0f, nDotL), (nDotL < 0f || nDotH < 0f) ? 0f : MathF.Pow(nDotH, m), 1f)' -Whole -pixelModel '2, 0'

Group 'A number out'
foreach ($type in $F) {
    $body = if ($type -eq 'float') { 'MathF.Abs(x)' } else { 'MathF.Sqrt(Dot(x, x))' }
    Add 'float' 'Length' 'length' "$type x" $null $body -Whole -pixelModel '2, 0'
}
foreach ($type in $F) { Add 'float' 'Distance' 'distance' "$type x, $type y" $null 'Length(x - y)' -Whole -pixelModel '2, 0' }
foreach ($types in $F, $I[1..3]) {
    foreach ($type in $types) {
        $size = SizeOf $type
        $body = if ($size -eq 1) { 'x * y' } else { Each $size { param($c) "x.$c * y.$c" } ' + ' }
        $return = if ($type.StartsWith('Int')) { 'int' } else { 'float' }
        Add $return 'Dot' 'dot' "$type x, $type y" $null $body -Whole
    }
}

Group 'Tests'
foreach ($types in $F, $I, $B) {
    $test = if ($types[0] -eq 'float') { ' != 0f' } elseif ($types[0] -eq 'int') { ' != 0' } else { '' }
    foreach ($type in $types) {
        $size = SizeOf $type
        $all = if ($size -eq 1) { "x$test" } else { Each $size { param($c) "x.$c$test" } ' && ' }
        $any = if ($size -eq 1) { "x$test" } else { Each $size { param($c) "x.$c$test" } ' || ' }
        Add 'bool' 'All' 'all' "$type x" $null $all -Whole
        Add 'bool' 'Any' 'any' "$type x" $null $any -Whole
    }
}
foreach ($index in 0..3) {
    Add $B[$index] 'IsNan' 'isnan' "$($F[$index]) x" $null 'float.IsNaN({x})' -pixelModel '2, 0'
    Add $B[$index] 'IsInf' 'isinf' "$($F[$index]) x" $null 'float.IsInfinity({x})' -pixelModel '2, 0'
}
foreach ($type in $F) { Add 'void' 'Clip' 'clip' "$type x" }

Group 'More than one result'
foreach ($type in $F) { Add 'void' 'SinCos' 'sincos' "$type x, out $type s, out $type c" $null '{ s = Sin(x); c = Cos(x); }' -pixelModel '2, 0' }
foreach ($type in $F) { Add $type 'Modf' 'modf' "$type x, out $type integer" $null '{ integer = Trunc(x); return x - integer; }' -pixelModel '2, 0' }

Group 'Matrices. Mul is the matrix product; * multiplies number by number'
function Det3([string[]]$m) {
    # The cells of three rows, row by row.
    return "$($m[0]) * ($($m[4]) * $($m[8]) - $($m[5]) * $($m[7])) - $($m[1]) * ($($m[3]) * $($m[8]) - $($m[5]) * $($m[6])) + $($m[2]) * ($($m[3]) * $($m[7]) - $($m[4]) * $($m[6]))"
}
foreach ($rows in 2..4) {
    foreach ($columns in 2..4) {
        $matrix = "Float${rows}x${columns}"
        $vectorTimes = (1..$columns | ForEach-Object { $column = $_; (1..$rows | ForEach-Object { "x.$($components[$_ - 1]) * y.M$_$column" }) -join ' + ' }) -join ', '
        Add "Float$columns" 'Mul' 'mul' "Float$rows x, $matrix y" $null "new Float$columns($vectorTimes)" -Whole
        $timesVector = (1..$rows | ForEach-Object { $row = $_; (1..$columns | ForEach-Object { "x.M$row$_ * y.$($components[$_ - 1])" }) -join ' + ' }) -join ', '
        Add "Float$rows" 'Mul' 'mul' "$matrix x, Float$columns y" $null "new Float$rows($timesVector)" -Whole
        foreach ($other in 2..4) {
            $product = @()
            foreach ($row in 1..$rows) { foreach ($column in 1..$other) { $product += ((1..$columns | ForEach-Object { "x.M$row$_ * y.M$_$column" }) -join ' + ') } }
            Add "Float${rows}x${other}" 'Mul' 'mul' "$matrix x, Float${columns}x${other} y" $null "new Float${rows}x${other}($($product -join ', '))" -Whole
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
            Add 'float' 'Determinant' 'determinant' "$matrix x" $null $body -Whole -pixelModel '2, 0'
        }
    }
}

Group 'The bits of a number'
foreach ($index in 0..3) {
    Add $F[$index] 'AsFloat' 'asfloat' "$($I[$index]) x" '4, 0' 'BitConverter.Int32BitsToSingle({x})'
    Add $F[$index] 'AsFloat' 'asfloat' "$($U[$index]) x" '4, 0' 'BitConverter.UInt32BitsToSingle({x})'
    Add $I[$index] 'AsInt' 'asint' "$($F[$index]) x" '4, 0' 'BitConverter.SingleToInt32Bits({x})'
    Add $I[$index] 'AsInt' 'asint' "$($U[$index]) x" '4, 0' 'unchecked((int){x})'
    Add $U[$index] 'AsUInt' 'asuint' "$($F[$index]) x" '4, 0' 'BitConverter.SingleToUInt32Bits({x})'
    Add $U[$index] 'AsUInt' 'asuint' "$($I[$index]) x" '4, 0' 'unchecked((uint){x})'
}
foreach ($type in $U) {
    Add $type 'CountBits' 'countbits' "$type x" '5, 0' '(uint)System.Numerics.BitOperations.PopCount({x})'
    Add $type 'ReverseBits' 'reversebits' "$type x" '5, 0'
    Add $type 'FirstBitHigh' 'firstbithigh' "$type x" '5, 0'
    Add $type 'FirstBitLow' 'firstbitlow' "$type x" '5, 0'
}
foreach ($type in $I) { Add $type 'FirstBitHigh' 'firstbithigh' "$type x" '5, 0' }

# long and ulong are int64_t and uint64_t, which HLSL has from 6.0 on, as numbers only (HLSL has
# vectors of them; CS2X not yet). An int with a uint is a long in C#, so "Max(i, u)" is the
# function of long here, as "i + u" is a long: the analyzer says that it needs HLSL 6.0.
Group 'The 64-bit integers of HLSL 6.0'
Add 'long' 'Abs' 'abs' 'long x' '6, 0' 'Math.Abs({x})'
Add 'int' 'Sign' 'sign' 'long x' '6, 0' 'Math.Sign({x})'
foreach ($type in 'long', 'ulong') {
    Add $type 'Max' 'max' "$type x, $type y" '6, 0' 'Math.Max({x}, {y})'
    Add $type 'Min' 'min' "$type x, $type y" '6, 0' 'Math.Min({x}, {y})'
    Add $type 'Clamp' 'clamp' "$type x, $type min, $type max" '6, 0' 'Math.Min(Math.Max({x}, {min}), {max})'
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

'{0} lines of vectors, {1} of matrices, {2} of functions' -f $vectors.Count, $matrices.Count, $intrinsics.Count
