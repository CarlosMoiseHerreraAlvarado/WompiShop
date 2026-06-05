using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace wompi.Helpers
{
    public static class DataTableHelper
    {
        public static DataTable ToDataTable<T>(IList<T> items, string tableName)
        {
            DataTable dt = new DataTable(tableName);
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                // Crystal Reports no soporta Nullable, usar tipo base
                Type colType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                
                // Saltar propiedades de navegación (objetos complejos/colecciones) excepto string
                if (colType.IsClass && colType != typeof(string))
                    continue;

                dt.Columns.Add(prop.Name, colType);
            }

            foreach (var item in items)
            {
                var values = new List<object>();
                foreach (var prop in props)
                {
                    Type colType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    if (colType.IsClass && colType != typeof(string))
                        continue;

                    var val = prop.GetValue(item);
                    values.Add(val ?? DBNull.Value);
                }
                dt.Rows.Add(values.ToArray());
            }
            return dt;
        }
    }
}


