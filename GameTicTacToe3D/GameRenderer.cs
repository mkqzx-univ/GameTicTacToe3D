namespace GameTicTacToe3D;

public class GameRenderer : IDisposable
{
    private readonly PictureBox _pictureBox;
    public Game? Game;

    private static readonly Vector3[][] Cube =
    {
        new[]
        {
            new Vector3(-1, -1, -1),
            new Vector3(-1, 1, -1),
            new Vector3(1, 1, -1),
            new Vector3(1, -1, -1),
        },
        new[]
        {
            new Vector3(-1, -1, 1),
            new Vector3(-1, 1, 1),
            new Vector3(1, 1, 1),
            new Vector3(1, -1, 1),
        },
        new[]
        {
            new Vector3(-1, -1, -1),
            new Vector3(-1, 1, -1),
            new Vector3(-1, 1, 1),
            new Vector3(-1, -1, 1),
        },
        new[]
        {
            new Vector3(1, -1, -1),
            new Vector3(1, 1, -1),
            new Vector3(1, 1, 1),
            new Vector3(1, -1, 1),
        },
        new[]
        {
            new Vector3(-1, -1, -1),
            new Vector3(-1, -1, 1),
            new Vector3(1, -1, 1),
            new Vector3(1, -1, -1),
        },
        new[]
        {
            new Vector3(-1, 1, -1),
            new Vector3(-1, 1, 1),
            new Vector3(1, 1, 1),
            new Vector3(1, 1, -1),
        },
    };

    public GameRenderer(PictureBox pictureBox)
    {
        _pictureBox = pictureBox;
        _pictureBox.Paint += OnPaint;
    }

    public void Dispose()
    {
        _pictureBox.Paint -= OnPaint;
    }

    private Point Screen(Vector2 point)
    {
        return new Point(
            (int)((point.X / 2 + 0.5f) * _pictureBox.Width),
            (int)((1 - (point.Y / 2 + 0.5f)) * _pictureBox.Height)
        );
    }

    private static Vector3[] TranslateFace(Vector3[] points, Vector3 amount)
    {
        return points.Select(e => e.Translate(amount)).ToArray();
    }

    private static Vector3[][] TranslateObject(Vector3[][] faces, Vector3 amount)
    {
        return faces.Select(e => TranslateFace(e, amount)).ToArray();
    }

    private static Vector3[] RotateFaceXz(Vector3[] points, float angle)
    {
        return points.Select(e => e.RotateXz(angle)).ToArray();
    }

    private static Vector3[][] RotateObjectXz(Vector3[][] faces, float angle)
    {
        return faces.Select(e => RotateFaceXz(e, angle)).ToArray();
    }

    private void DrawFace(Graphics g, Color color, bool stroke, Vector3[] points)
    {
        Point[] screenPoints = points.Select(e => Screen(e.Project())).ToArray();

        using (Pen pen = new Pen(color, 1))
        {
            g.DrawPolygon(pen, screenPoints);
        }

        if (stroke)
        {
            return;
        }

        using (SolidBrush brush = new SolidBrush(color))
        {
            g.FillPolygon(brush, screenPoints);
        }
    }

    private void DrawObject(Graphics g, Color color, bool stroke, Vector3[][] faces)
    {
        foreach (var face in faces)
        {
            DrawFace(g, color, stroke, face);
        }
    }

    public class SceneObject
    {
        public Color Color;
        public bool Stroke;
        public Vector3[][] Object;
        public Vector3 Position;
    }

    private int _angleDegrees;

    private void DrawScene(Graphics g, SceneObject[] objects, float angle, float zDistance)
    {
        var transformedObjects = objects.Select(e => (
            TranslateObject(RotateObjectXz(TranslateObject(e.Object, e.Position), angle), new Vector3(0, 0, zDistance)),
            e.Color,
            e.Stroke)
        ).Select(e => (
            e.Item1,
            e.Color,
            e.Stroke,
            e.Item1.Average(face => face.Average(point => point.Z))
        )).OrderByDescending(obj => obj.Item4).ToArray();

        double minDistance = transformedObjects.Min(obj => obj.Item4);
        double maxDistance = transformedObjects.Max(obj => obj.Item4);

        foreach (var (obj, color, stroke, distance) in transformedObjects)
        {
            var shadedColor = color;
            if (!stroke)
            {
                double shadow = 1 - (distance - minDistance) / (maxDistance - minDistance) * 0.25;
                shadedColor = Color.FromArgb(255, (byte)(color.R * shadow), (byte)(color.G * shadow),
                    (byte)(color.B * shadow));
            }

            DrawObject(g, shadedColor, stroke, obj);
        }
    }

    private void OnPaint(object sender, PaintEventArgs e)
    {
        if (Game == null)
        {
            return;
        }

        var g = e.Graphics;

        g.Clear(SystemColors.Control);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        SceneObject[] objects = new SceneObject[3 * 3 * 3];

        const float spacing = 2.75f;
        const float zDistance = 10f;

        int index = 0;
        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                for (int z = 0; z < 3; z++)
                {
                    Color color;
                    bool stroke;

                    switch (Game.Field[x, y, z])
                    {
                        case Game.None:
                            color = Color.Black;
                            stroke = true;
                            break;
                        case Game.Cross:
                            color = Color.Salmon;
                            stroke = false;
                            break;
                        case Game.Zero:
                            color = Color.LightSkyBlue;
                            stroke = false;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    objects[index++] = new SceneObject
                    {
                        Color = color,
                        Stroke = stroke,
                        Object = Cube,
                        Position = new Vector3((x - 1) * spacing, (y - 1) * spacing, (z - 1) * spacing),
                    };
                }
            }
        }

        DrawScene(g, objects, (float)(_angleDegrees * Math.PI / 180), zDistance);
    }

    public void Redraw() => _pictureBox.Invalidate();

    public void SetRotation(int amount)
    {
        _angleDegrees = amount;
        Redraw();
    }
}