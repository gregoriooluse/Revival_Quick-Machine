using System;

namespace QuickMotorV2
{
    public abstract class FemmObjectShared<T> : FemmObject
    {
        /// <summary>
        /// Indexes of shared femm points between this object and another
        /// </summary>
        protected int[] sharedPoints;

        protected FemmObjectShared()
        {
            if (!typeof (T).IsEnum)
                throw new ArgumentException("Generic type must be of Enum type");
        }

        /// <summary>
        /// Gets the specified shared point
        /// </summary>
        /// <param name="pointFemm">The point femm.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public virtual FemmPoint SharedPoint(T pointFemm)
        {
            int index = sharedPoints[Convert.ToInt32(pointFemm)];
            return FemmPoints[index];
        }
    }
}