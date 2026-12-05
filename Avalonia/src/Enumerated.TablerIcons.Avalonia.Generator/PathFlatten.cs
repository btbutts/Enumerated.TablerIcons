using System.Globalization;
using System.Text;

namespace Enumerated.TablerIcons.Avalonia.Generator;

/// <summary>
/// Converts an SVG path to absolute M, L, C, and Z commands in the same
/// 24×24 grid. Quadratics and smooth curves are exact. Elliptical arcs are
/// split into cubics of at most 90 degrees. Stroke width is not part of the
/// result.
/// </summary>
internal static class PathFlatten
{
    public static string ToAbsoluteCubics(string data)
    {
        var parser = new Parser(data);
        parser.Run();
        return parser.Output.ToString();
    }

    sealed class Parser
    {
        readonly string _source;
        int _index;
        double _x;
        double _y;
        double _startX;
        double _startY;
        double _lastCubicX;
        double _lastCubicY;
        double _lastQuadX;
        double _lastQuadY;
        char _lastCommand;
        public StringBuilder Output { get; } = new();

        public Parser(string source) => _source = source;

        public void Run()
        {
            char command = '\0';
            while (true)
            {
                SkipSeparators();
                if (_index >= _source.Length)
                    break;

                var next = _source[_index];
                if (IsCommand(next))
                {
                    command = next;
                    _index++;
                }
                else if (command == '\0')
                {
                    throw Error("path does not start with a command");
                }

                switch (command)
                {
                    case 'M':
                        MoveTo(ReadNumber(), ReadNumber(), absolute: true);
                        command = 'L';
                        break;
                    case 'm':
                        MoveTo(ReadNumber(), ReadNumber(), absolute: false);
                        command = 'l';
                        break;
                    case 'L':
                        LineTo(ReadNumber(), ReadNumber());
                        break;
                    case 'l':
                        LineTo(_x + ReadNumber(), _y + ReadNumber());
                        break;
                    case 'H':
                        LineTo(ReadNumber(), _y);
                        break;
                    case 'h':
                        LineTo(_x + ReadNumber(), _y);
                        break;
                    case 'V':
                        LineTo(_x, ReadNumber());
                        break;
                    case 'v':
                        LineTo(_x, _y + ReadNumber());
                        break;
                    case 'C':
                        Cubic(ReadNumber(), ReadNumber(), ReadNumber(), ReadNumber(), ReadNumber(), ReadNumber());
                        break;
                    case 'c':
                        Cubic(_x + ReadNumber(), _y + ReadNumber(), _x + ReadNumber(), _y + ReadNumber(), _x + ReadNumber(), _y + ReadNumber());
                        break;
                    case 'S':
                        SmoothCubic(ReadNumber(), ReadNumber(), ReadNumber(), ReadNumber());
                        break;
                    case 's':
                        SmoothCubic(_x + ReadNumber(), _y + ReadNumber(), _x + ReadNumber(), _y + ReadNumber());
                        break;
                    case 'Q':
                        Quadratic(ReadNumber(), ReadNumber(), ReadNumber(), ReadNumber());
                        break;
                    case 'q':
                        Quadratic(_x + ReadNumber(), _y + ReadNumber(), _x + ReadNumber(), _y + ReadNumber());
                        break;
                    case 'T':
                        SmoothQuadratic(ReadNumber(), ReadNumber());
                        break;
                    case 't':
                        SmoothQuadratic(_x + ReadNumber(), _y + ReadNumber());
                        break;
                    case 'A':
                        Arc(ReadNumber(), ReadNumber(), ReadNumber(), ReadFlag(), ReadFlag(), ReadNumber(), ReadNumber());
                        break;
                    case 'a':
                        Arc(ReadNumber(), ReadNumber(), ReadNumber(), ReadFlag(), ReadFlag(), _x + ReadNumber(), _y + ReadNumber());
                        break;
                    case 'Z':
                    case 'z':
                        Close();
                        break;
                    default:
                        throw Error($"unsupported command '{command}'");
                }
            }
        }

        void MoveTo(double x, double y, bool absolute)
        {
            if (!absolute)
            {
                x += _x;
                y += _y;
            }

            _x = x;
            _y = y;
            _startX = x;
            _startY = y;
            _lastCommand = 'M';
            AppendCommand('M');
            AppendNumber(x);
            AppendNumber(y);
        }

        void LineTo(double x, double y)
        {
            if (NearlySame(_x, _y, x, y))
            {
                _x = x;
                _y = y;
                _lastCommand = 'L';
                return;
            }

            _x = x;
            _y = y;
            _lastCommand = 'L';
            AppendCommand('L');
            AppendNumber(x);
            AppendNumber(y);
        }

        void Cubic(double c1x, double c1y, double c2x, double c2y, double x, double y)
        {
            _lastCubicX = c2x;
            _lastCubicY = c2y;
            _x = x;
            _y = y;
            _lastCommand = 'C';
            AppendCommand('C');
            AppendNumber(c1x);
            AppendNumber(c1y);
            AppendNumber(c2x);
            AppendNumber(c2y);
            AppendNumber(x);
            AppendNumber(y);
        }

        void SmoothCubic(double c2x, double c2y, double x, double y)
        {
            var c1x = _x;
            var c1y = _y;
            if (_lastCommand == 'C')
            {
                c1x = (2 * _x) - _lastCubicX;
                c1y = (2 * _y) - _lastCubicY;
            }

            Cubic(c1x, c1y, c2x, c2y, x, y);
        }

        void Quadratic(double cx, double cy, double x, double y)
        {
            var c1x = _x + ((2d / 3d) * (cx - _x));
            var c1y = _y + ((2d / 3d) * (cy - _y));
            var c2x = x + ((2d / 3d) * (cx - x));
            var c2y = y + ((2d / 3d) * (cy - y));
            Cubic(c1x, c1y, c2x, c2y, x, y);
            _lastQuadX = cx;
            _lastQuadY = cy;
            _lastCommand = 'Q';
        }

        void SmoothQuadratic(double x, double y)
        {
            var cx = _x;
            var cy = _y;
            if (_lastCommand == 'Q')
            {
                cx = (2 * _x) - _lastQuadX;
                cy = (2 * _y) - _lastQuadY;
            }

            Quadratic(cx, cy, x, y);
        }

        void Arc(double rx, double ry, double rotationDegrees, bool large, bool sweep, double x2, double y2)
        {
            if (NearlySame(_x, _y, x2, y2))
                return;

            if (rx == 0 || ry == 0)
            {
                LineTo(x2, y2);
                return;
            }

            rx = Math.Abs(rx);
            ry = Math.Abs(ry);
            var phi = rotationDegrees * (Math.PI / 180d);
            var cosPhi = Math.Cos(phi);
            var sinPhi = Math.Sin(phi);
            var dx = (_x - x2) / 2d;
            var dy = (_y - y2) / 2d;
            var x1p = (cosPhi * dx) + (sinPhi * dy);
            var y1p = (-sinPhi * dx) + (cosPhi * dy);

            var rxsq = rx * rx;
            var rysq = ry * ry;
            var x1psq = x1p * x1p;
            var y1psq = y1p * y1p;
            var lambda = (x1psq / rxsq) + (y1psq / rysq);
            if (lambda > 1)
            {
                var grow = Math.Sqrt(lambda);
                rx *= grow;
                ry *= grow;
                rxsq = rx * rx;
                rysq = ry * ry;
            }

            var den = (rxsq * y1psq) + (rysq * x1psq);
            var num = Math.Max(0, (rxsq * rysq) - (rxsq * y1psq) - (rysq * x1psq));
            var coef = den == 0 ? 0 : Math.Sqrt(num / den);
            if (large == sweep)
                coef = -coef;

            var cxp = coef * ((rx * y1p) / ry);
            var cyp = coef * ((-ry * x1p) / rx);
            var cx = ((cosPhi * cxp) - (sinPhi * cyp)) + ((_x + x2) / 2d);
            var cy = ((sinPhi * cxp) + (cosPhi * cyp)) + ((_y + y2) / 2d);
            var theta1 = VectorAngle(1, 0, (x1p - cxp) / rx, (y1p - cyp) / ry);
            var delta = VectorAngle((x1p - cxp) / rx, (y1p - cyp) / ry, (-x1p - cxp) / rx, (-y1p - cyp) / ry);
            if (!sweep && delta > 0)
                delta -= 2 * Math.PI;
            else if (sweep && delta < 0)
                delta += 2 * Math.PI;

            // A quarter, half, or three-quarter circle lands on an integer
            // multiple of 90 degrees. libm on macOS and Linux can round that
            // value to opposite sides of the integer, and Math.Ceiling then
            // emits a different number of cubics for the same arc. Snap those
            // boundaries so the Swift files are identical on both platforms.
            var ratio = Math.Abs(delta) / (Math.PI / 2d);
            var nearest = Math.Round(ratio, MidpointRounding.AwayFromZero);
            if (Math.Abs(ratio - nearest) <= 1e-6)
                ratio = nearest;
            var segments = Math.Max(1, (int)Math.Ceiling(ratio - 1e-12));
            var step = delta / segments;
            for (var i = 0; i < segments; i++)
            {
                var t1 = theta1 + (step * i);
                var t2 = t1 + step;
                var endIsExact = i == segments - 1;
                ArcSegment(cx, cy, rx, ry, cosPhi, sinPhi, t1, t2, endIsExact ? x2 : null, endIsExact ? y2 : null);
            }

            _lastCommand = 'A';
        }

        void ArcSegment(double cx, double cy, double rx, double ry, double cosPhi, double sinPhi, double t1, double t2, double? exactX, double? exactY)
        {
            var k = (4d / 3d) * Math.Tan((t2 - t1) / 4d);
            var (p1x, p1y) = Ellipse(cx, cy, rx, ry, cosPhi, sinPhi, t1);
            var (p2x, p2y) = Ellipse(cx, cy, rx, ry, cosPhi, sinPhi, t2);
            var (d1x, d1y) = EllipseDerivative(rx, ry, cosPhi, sinPhi, t1);
            var (d2x, d2y) = EllipseDerivative(rx, ry, cosPhi, sinPhi, t2);
            Cubic(
                p1x + (k * d1x),
                p1y + (k * d1y),
                p2x - (k * d2x),
                p2y - (k * d2y),
                exactX ?? p2x,
                exactY ?? p2y);
        }

        static (double X, double Y) Ellipse(double cx, double cy, double rx, double ry, double cosPhi, double sinPhi, double t)
        {
            var ex = rx * Math.Cos(t);
            var ey = ry * Math.Sin(t);
            return (
                ((cosPhi * ex) - (sinPhi * ey)) + cx,
                ((sinPhi * ex) + (cosPhi * ey)) + cy);
        }

        static (double X, double Y) EllipseDerivative(double rx, double ry, double cosPhi, double sinPhi, double t)
        {
            var ex = -rx * Math.Sin(t);
            var ey = ry * Math.Cos(t);
            return ((cosPhi * ex) - (sinPhi * ey), (sinPhi * ex) + (cosPhi * ey));
        }

        static double VectorAngle(double ux, double uy, double vx, double vy)
        {
            var dot = (ux * vx) + (uy * vy);
            var lengths = Math.Sqrt((ux * ux) + (uy * uy)) * Math.Sqrt((vx * vx) + (vy * vy));
            var cosine = lengths == 0 ? 0 : Math.Clamp(dot / lengths, -1, 1);
            var angle = Math.Acos(cosine);
            if ((ux * vy) - (uy * vx) < 0)
                angle = -angle;
            return angle;
        }

        void Close()
        {
            _x = _startX;
            _y = _startY;
            _lastCommand = 'Z';
            AppendCommand('Z');
        }

        void AppendCommand(char command)
        {
            Output.Append(command);
        }

        void AppendNumber(double value)
        {
            var rounded = Math.Round(value, 6, MidpointRounding.AwayFromZero);
            if (rounded == 0)
                rounded = 0;
            Output.Append(' ');
            Output.Append(rounded.ToString("0.######", CultureInfo.InvariantCulture));
        }

        bool ReadFlag() => ReadNumber() != 0;

        double ReadNumber()
        {
            SkipSeparators();
            if (_index >= _source.Length)
                throw Error("expected a number");

            var start = _index;
            var c = _source[_index];
            if (c is '+' or '-')
                _index++;

            var sawDigit = false;
            var sawDot = false;
            while (_index < _source.Length)
            {
                c = _source[_index];
                if (c is >= '0' and <= '9')
                {
                    sawDigit = true;
                    _index++;
                    continue;
                }

                if (c == '.' && !sawDot)
                {
                    sawDot = true;
                    _index++;
                    continue;
                }

                break;
            }

            if (_index < _source.Length && _source[_index] is 'e' or 'E')
            {
                var exponent = _index;
                _index++;
                if (_index < _source.Length && _source[_index] is '+' or '-')
                    _index++;
                var exponentDigit = false;
                while (_index < _source.Length && _source[_index] is >= '0' and <= '9')
                {
                    exponentDigit = true;
                    _index++;
                }

                if (!exponentDigit)
                    _index = exponent;
            }

            if (!sawDigit)
            {
                _index = start;
                throw Error("expected a number");
            }

            return double.Parse(_source[start.._index], NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        void SkipSeparators()
        {
            while (_index < _source.Length)
            {
                var c = _source[_index];
                if (c is ' ' or '\t' or '\r' or '\n' or ',')
                {
                    _index++;
                    continue;
                }

                break;
            }
        }

        static bool IsCommand(char c) => c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z');

        static bool NearlySame(double x1, double y1, double x2, double y2)
            => Math.Abs(x1 - x2) < 1e-9 && Math.Abs(y1 - y2) < 1e-9;

        InvalidOperationException Error(string message)
            => new($"SVG path at offset {_index}: {message}. Source: {_source}");
    }
}
