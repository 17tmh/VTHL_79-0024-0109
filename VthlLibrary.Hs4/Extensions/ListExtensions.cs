namespace VthlLibrary.Hs4.Extensions
{
    public static class ListExtensions
    {
        public static bool IsEmpty<T>(this List<T> list)
        {
            return list.Count == 0;
        }

        public static bool HasElementsOfSingleType<T>(this List<T> list)
        {
            if (list.IsEmpty())
            {
                return true;
            }
            Type firstElementType = list[0].GetType();
            foreach (var element in list)
            {
                if (firstElementType.Equals(element.GetType()) == false)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
