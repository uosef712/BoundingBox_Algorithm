using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem
{
    // *****************************************
    // DON'T CHANGE CLASS OR FUNCTION NAME
    // YOU CAN ADD FUNCTIONS IF YOU NEED TO
    // *****************************************

    #region Helper structures
    public struct BoundingBox
    {
        public double minX;
        public double minY;
        public double maxX;
        public double maxY;
    }

    public struct Point
    {
        public double X;
        public double Y;
    }
    #endregion

    public static class PROBLEM_CLASS
    {
        #region YOUR CODE IS HERE                             //    0       N - 1
        public static int getMaxX_indx(Point[] Points, int N, int left, int right)
        {
            if (left == right) // base case 
                return left;

            int mid = (left + right) / 2;

            if (Points[mid].X < Points[(mid + 1) % N].X)
                return getMaxX_indx(Points, N, mid + 1, right);
            else
                return getMaxX_indx(Points, N, left, mid);

        }
                                                             //    0       maxX_indx
        public static int getMinY_indx(Point[] Points, int N, int left, int right)
        {
            if (left == right)
            { //    base case 
              //    if (Points[0].Y < Points[left].Y) // the special case i found where (maxX_indx = 1 )
              //       return 0;
                return left;
            }
            int mid = (left + right) / 2;
            if (Points[mid].Y > Points[(mid + 1) % N].Y)
                return getMinY_indx(Points, N, mid + 1, right);

            else
                return getMinY_indx(Points, N, left, mid);

        }
                                                           //    maxX_indx    N-1  
        public static int getMaxY_indx(Point[] Points, int N, int left, int right)
        {
            if (left == right)
            { // base case 
                if (Points[0].Y > Points[left].Y) // the special case i found where (maxX_indx = N -1 )
                    return 0;
                return left;
            } 
               
            int mid = (left + right) / 2;

            if (Points[mid].Y < Points[(mid + 1) % N].Y)
                return getMaxY_indx(Points, N, mid + 1, right);
            else
                return getMaxY_indx(Points, N, left, mid);

        }
        //Your Code is Here:
        //==================
        /// <summary>
        /// This function shall find the bounding box of a given convex polygon in an efficient way (i.e. minX, maxX, minY, maxY)..
        /// </summary>
        /// <param name="Points">Array of the convex polygon points in counterclockwise order</param>
        /// <param name="N">The number of the polygon's points</param>
        /// <returns>BoundingBox object containing the values of the four points of the bounding box</returns>
        public static BoundingBox RequiredFunction(Point[] Points, int N)
        {
            BoundingBox box = new BoundingBox();
            box.minX = Points[0].X; // we sure about this as the 1st point is the leftmost
            int maxX_indx = getMaxX_indx(Points, N,0,N-1);
            box.maxX = Points[maxX_indx].X;

            // we will use maxX index to limit iterations by 1/2 N
            box.maxY = Points[getMaxY_indx(Points, N, maxX_indx,N-1)].Y; 
            box.minY = Points[getMinY_indx(Points, N ,0 , maxX_indx)].Y;
            return box;
        }
        #endregion 
    }
}