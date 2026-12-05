using System.Collections.Generic;
using UnityEngine;

public class PhysicsMath
{
    public static Quaternion2D FromMatrix(Matrix2x2 m)
    {
        float angle = Mathf.Atan2(m.values[1][0], m.values[0][0]);
        return Quaternion2D.FromEuler(angle * Mathf.Rad2Deg);
    }

    public static Vector2 DirectionToTarget(Vector2 from, Vector2 to)
    {
        return Normalize(to - from);
    }

    public static Vector2 Normalize(Vector2 v)
    {
        float magnitude = Pythagorean(v.x, v.y);
        return new Vector2(v.x / magnitude, v.y / magnitude);
    }

    public static float DotProduct(Vector2 a, Vector2 b)
    {
        return a.x * b.x + a.y * b.y;
    }

    public static float AngleBetween(Vector2 a, Vector2 b)
    {
        float magnitudeA = Pythagorean(a.x, a.y);
        float magnitudeB = Pythagorean(b.x, b.y);
        float value = DotProduct(a, b) / (magnitudeA * magnitudeB);
        value = Mathf.Clamp(value, -1f, 1f);

        return Mathf.Acos(value) * Mathf.Rad2Deg;
    }

    public static float CalculateAngleRadians(float opposite, float adjacent)
    {
        return Mathf.Atan2(opposite, adjacent);
    }

    public static float Pythagorean(float a, float b)
    {
        return Mathf.Sqrt(a * a + b * b);
    }

    public static float Sin(float radians)
    {
        return Mathf.Sin(radians);
    }

    public static float Cos(float radians)
    {
        return Mathf.Cos(radians);
    }

    public static Matrix2x2 Multiply(Matrix2x2 m1, Matrix2x2 m2)
    {
        return new Matrix2x2(
            m1.values[0][0] * m2.values[0][0] + m1.values[0][1] * m2.values[1][0], m1.values[0][0] * m2.values[0][1] + m1.values[0][1] * m2.values[1][1],
            m1.values[1][0] * m2.values[0][0] + m1.values[1][1] * m2.values[1][0], m1.values[1][0] * m2.values[0][1] + m1.values[1][1] * m2.values[1][1]
        );
    }

    public static Vector2 Multiply(Matrix2x2 m, Vector2 v)
    {
        return new Vector2(
            m.values[0][0] * v.x + m.values[0][1] * v.y,
            m.values[1][0] * v.x + m.values[1][1] * v.y
        );
    }

    public static Matrix2x2 RotationMatrix(float angleDegrees)
    {
        float angleRad = angleDegrees * Mathf.Deg2Rad;
        return new Matrix2x2(
            Mathf.Cos(angleRad), -Mathf.Sin(angleRad),
            Mathf.Sin(angleRad), Mathf.Cos(angleRad)
        );
    }

    public static Matrix2x2 ScaleMatrix(float scaleX, float scaleY)
    {
        return new Matrix2x2(scaleX, 0f, 0f, scaleY);
    }

    public static float PointDirectionAngle(Vector2 from, Vector2 to)
    {
        Vector2 d = to - from;
        return CalculateAngleRadians(d.y, d.x) * Mathf.Rad2Deg;
    }

    public static Quaternion PointDirection(Vector2 from, Vector2 to)
    {
        Quaternion2D q = Quaternion2D.FromEuler(PointDirectionAngle(from, to));
        return new Quaternion(0f, 0f, q.z, q.w);
    }

    public static float Lerp(float a, float b, float c)
    {
        return a + (b - a) * c;
    }

    public static Vector2 Lerp(Vector2 a, Vector2 b, float c)
    {
        return new Vector2(Lerp(a.x, b.x, c), Lerp(a.y, b.y, c));
    }

    public static void Translate(Transform transform, Vector3 translate)
    {
        Quaternion2D qat = new Quaternion2D(transform.rotation.w, 0f, 0f, transform.rotation.z);
        Vector2 world = qat.Rotate(new Vector2(translate.x, translate.y));
        transform.position = new Vector3(transform.position.x + world.x, transform.position.y + world.y, transform.position.z + translate.z);
    }
}

public class Matrix2x2
{
    public List<List<float>> values;

    public Matrix2x2(float a, float b, float c, float d)
    {
        values = new List<List<float>> {
            new List<float> { a, b },
            new List<float> { c, d }
        };
    }
}

public class Quaternion2D
{
    public float w, x, y, z;

    public Quaternion2D(float w, float x, float y, float z)
    {
        this.w = w;
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static Quaternion2D FromEuler(float angleDegrees)
    {
        float angleRad = angleDegrees * Mathf.Deg2Rad;
        return new Quaternion2D(Mathf.Cos(angleRad * 0.5f), 0f, 0f, Mathf.Sin(angleRad * 0.5f));
    }

    public Quaternion2D Conjugate()
    {
        return new Quaternion2D(w, -x, -y, -z);
    }

    public Quaternion2D Multiply(Quaternion2D q)
    {
        return new Quaternion2D(
            w * q.w - x * q.x - y * q.y - z * q.z,
            w * q.x + x * q.w + y * q.z - z * q.y,
            w * q.y + y * q.w + z * q.x - x * q.z,
            w * q.z + z * q.w + x * q.y - y * q.x
        );
    }

    public Vector2 Rotate(Vector2 v)
    {
        Quaternion2D vQuad = new Quaternion2D(0f, v.x, v.y, 0f);
        Quaternion2D multipliedQuad = Multiply(vQuad);
        Quaternion2D conjugated = multipliedQuad.Multiply(Conjugate());
        return new Vector2(conjugated.x, conjugated.y);
    }
}