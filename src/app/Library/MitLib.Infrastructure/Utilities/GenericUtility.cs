using System;
using System.IO;
using System.Linq.Expressions;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MitLib.Infrastructure.Utilities
{
    public static class GenericUtility
    {
        /// <summary>
        /// Get next item of the passed in enum type, and get back to the first item if current item is the last one.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="src"></param>
        /// <returns></returns>
        public static T Next<T>(this T src) where T : struct
        {
            if (!typeof(T).IsEnum)
                throw new ArgumentException(string.Format("Argumnent {0} is not an Enum", typeof(T).FullName));

            T[] enumItems = (T[])Enum.GetValues(src.GetType());
            int nextIndex = Array.IndexOf<T>(enumItems, src) + 1;
            return (enumItems.Length == nextIndex) ? enumItems[0] : enumItems[nextIndex];
        }

        /// <summary>
        /// Get current field or property variable's name.
        /// </summary>
        /// <param name="lambda"></param>
        /// <returns></returns>
        public static string GetMemberName<T>(Expression<Func<T>> property)
        {
            var lambdaExpression = property as LambdaExpression;

            if (lambdaExpression == null)
                throw new ArgumentException(@"Lambda expression return value can't be null", "property");

            var member = lambdaExpression.Body as MemberExpression;
            if (member == null)
                throw new NotSupportedException("The bode of lambda is not a member-expression");
            return member.Member.Name;
        }

        public static void SaveImgSouceToFile(string filePath, ImageSource img)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                BitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(img as BitmapSource));
                encoder.Save(fileStream);
            }
        }
    }
}