namespace GameTicTacToe3D;

public struct Vector3 {
    public float X;
    public float Y;
    public float Z;

    public Vector3(float x, float y, float z) {
        X = x;
        Y = y;
        Z = z;
    }

    public Vector2 Project() {
        return new Vector2(
            X / Z,
            Y / Z
        );
    }

    public Vector3 Translate(Vector3 amount) {
        return new Vector3(
            X + amount.X,
            Y + amount.Y,
            Z + amount.Z
        );
    }

    public Vector3 RotateXz(float angle) {
        float sin = (float)System.Math.Sin(angle);
        float cos = (float)System.Math.Cos(angle);

        return new Vector3(
            X * cos - Z * sin,
            Y,
            X * sin + Z * cos
        );
    }
}
