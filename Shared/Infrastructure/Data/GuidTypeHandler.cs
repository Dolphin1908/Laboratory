using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Shared.Infrastructure.Data
{
    public class GuidTypeHandler : SqlMapper.TypeHandler<Guid>
    {
        // Khi C# lưu xuống SQLite -> Biến Guid thành Chuỗi
        public override void SetValue(IDbDataParameter parameter, Guid value)
        {
            parameter.Value = value.ToString();
        }

        // Khi SQLite đọc lên C# -> Parse Chuỗi thành Guid
        public override Guid Parse(object value)
        {
            if (value is string stringValue)
            {
                return Guid.Parse(stringValue);
            }
            if (value is byte[] byteArray)
            {
                return new Guid(byteArray);
            }

            return Guid.Empty;
        }
    }
}
