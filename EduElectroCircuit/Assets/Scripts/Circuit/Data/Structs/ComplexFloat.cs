/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: ComplexFloat
 */

using System;

/// <summary>
/// Represents a complex number with real and imaginary components,
/// including support for an infinite value.
/// </summary>
[Serializable]
public struct ComplexFloat
{
    /// <summary>
    /// The real component of the complex number.
    /// </summary>
    public float real;
    /// <summary>
    /// The imaginary component of the complex number.
    /// </summary>
    public float imaginary;

    /// <summary>
    /// Indicates whether the complex number represents infinity.
    /// </summary>
    private bool infinite;
    private const float Epsilon = 1e-3f;

    /// <summary>
    /// Creates a complex number from its real and imaginary components.
    /// Can also initialize the number as infinite.
    /// </summary>
    /// <param name="real">The real component.</param>
    /// <param name="imaginary">The imaginary component.</param>
    /// <param name="infinite">Indicates whether the complex number represents infinity. Defaults to <see langword="false"/>.</param>
    public ComplexFloat(float real, float imaginary, bool infinite = false)
    {
        this.real = real;
        this.imaginary = imaginary;
        this.infinite = infinite;
    }

    /// <summary>
    /// Sets or clears the infinity flag of the complex number.
    /// </summary>
    /// <param name="isInfinite">Indicates whether the complex number should represent infinity.</param>
    public void SetNumberAsInf(bool isInfinite) => infinite = isInfinite;

    /// <summary>
    /// Calculates the magnitude (absolute value) of the complex number.
    /// </summary>
    /// <returns>The magnitude of the complex number.</returns>
    public float GetMagnitude() => (float)Math.Sqrt(real * real + imaginary * imaginary);

    public bool GetInfinite() => infinite;

    /// <summary>
    /// Resets the complex number to its default state (0 + 0i) and clears the infinity flag.
    /// </summary>
    public void Refresh()
    {
        real = 0f;
        imaginary = 0f;
        infinite = false;
    }

    #region "Math operations"

    /// <summary>
    /// Multiplies two complex numbers.
    /// </summary>
    /// <param name="a">The first complex number.</param>
    /// <param name="b">The second complex number.</param>
    /// <returns>The resulting complex number.</returns>
    public static ComplexFloat operator *(ComplexFloat a, ComplexFloat b)
        => new ComplexFloat(a.real * b.real - a.imaginary * b.imaginary, a.real * b.imaginary + a.imaginary * b.real, a.infinite || b.infinite);

    /// <summary>
    /// Multiplies a complex number by a real scalar.
    /// </summary>
    /// <param name="a">The complex number.</param>
    /// <param name="b">The scalar multiplier.</param>
    /// <returns>The resulting complex number.</returns>
    public static ComplexFloat operator *(ComplexFloat a, float b)
        => new ComplexFloat(a.real * b, a.imaginary * b, a.infinite);

    /// <summary>
    /// Divides one complex number by another.
    /// </summary>
    /// <param name="a">The dividend.</param>
    /// <param name="b">The divisor.</param>
    /// <returns>The resulting complex number.</returns>
    public static ComplexFloat operator /(ComplexFloat a, ComplexFloat b)
    {
        float denominator = b.real * b.real + b.imaginary * b.imaginary;
        float inv = 1f / denominator;
        if(a.GetMagnitude() == 0 && b.GetMagnitude() == 0)
        {
            return new ComplexFloat(1,0);
        }
        return new ComplexFloat((a.real * b.real + a.imaginary * b.imaginary) * inv, (a.imaginary * b.real - a.real * b.imaginary) * inv);
    }

    /// <summary>
    /// Divides a complex number by an integer scalar.
    /// </summary>
    /// <param name="a">The dividend.</param>
    /// <param name="b">The integer divisor.</param>
    /// <returns>The resulting complex number.</returns>
    public static ComplexFloat operator /(ComplexFloat a, int b)
    {
        return new ComplexFloat(a.real / b, a.imaginary / b);
    }

    /// <summary>
    /// Adds two complex numbers.
    /// </summary>
    /// <param name="a">The first complex number.</param>
    /// <param name="b">The second complex number.</param>
    /// <returns>The sum of the two complex numbers.</returns>
    public static ComplexFloat operator +(ComplexFloat a, ComplexFloat b)
        => new ComplexFloat(a.real + b.real, a.imaginary + b.imaginary, a.infinite || b.infinite);

    /// <summary>
    /// Subtracts one complex number from another.
    /// </summary>
    /// <param name="a">The first complex number.</param>
    /// <param name="b">The complex number to subtract.</param>
    /// <returns>The difference between the two complex numbers.</returns>
    public static ComplexFloat operator -(ComplexFloat a, ComplexFloat b)
        => new ComplexFloat(a.real - b.real, a.imaginary  - b.imaginary, a.infinite || b.infinite);

    /// <summary>
    /// Calculates the multiplicative inverse of the complex number.
    /// </summary>
    /// <returns>The multiplicative inverse of the complex number.</returns>
    public ComplexFloat Inverse()
    {
        if(real == 0 && imaginary == 0) return this;
        float denominator = real * real + imaginary * imaginary;
        float inv = 1f / denominator;
        return new ComplexFloat(real * inv, -imaginary * inv);
    }

    #endregion

    #region "Comparison"

    /// <summary>
    /// Determines whether the specified object is equal to this complex number.
    /// Equality is determined by comparing real and imaginary components within the specified tolerance.
    /// </summary>
    /// <param name="obj">The object to compare with this complex number.</param>
    /// <returns><see langword="true"/> if the object is a complex number with approximately equal components; otherwise, <see langword="false"/>.</returns>
    public override readonly bool Equals(object obj)
    {
        if (obj is not ComplexFloat other)
            return false;
        other = (ComplexFloat)obj;
        return
            Math.Abs(real - other.real) < Epsilon &&
            Math.Abs(imaginary - other.imaginary) < Epsilon;
    }

    /// <summary>
    /// Returns a hash code for this complex number.
    /// </summary>
    /// <returns>A hash code based on the real and imaginary components.</returns>
    public override readonly int GetHashCode()
    {
        int r = (int)(real / Epsilon);
        int i = (int)(imaginary / Epsilon);

        return HashCode.Combine(r, i);
    }

    /// <summary>
    /// Determines whether two complex numbers are equal.
    /// </summary>
    /// <param name="a">The first complex number.</param>
    /// <param name="b">The second complex number.</param>
    /// <returns><see langword="true"/> if both complex numbers are equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(ComplexFloat a, ComplexFloat b)
        => a.Equals(b);

    /// <summary>
    /// Determines whether two complex numbers are not equal.
    /// </summary>
    /// <param name="a">The first complex number.</param>
    /// <param name="b">The second complex number.</param>
    /// <returns><see langword="true"/> if the complex numbers are not equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(ComplexFloat a, ComplexFloat b)
        => !a.Equals(b);

    /// <summary>
    /// Determines whether the magnitude of a complex number equals the specified real value.
    /// </summary>
    /// <param name="a">The complex number.</param>
    /// <param name="b">The real value to compare against.</param>
    /// <returns><see langword="true"/> if the magnitude equals the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(ComplexFloat a, float b)
        => a.GetMagnitude() == b;

    /// <summary>
    /// Determines whether the magnitude of a complex number differs from the specified real value.
    /// </summary>
    /// <param name="a">The complex number.</param>
    /// <param name="b">The real value to compare against.</param>
    /// <returns><see langword="true"/> if the magnitude differs from the specified value; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(ComplexFloat a, float b)
        => a.GetMagnitude() != b;

    #endregion
}
