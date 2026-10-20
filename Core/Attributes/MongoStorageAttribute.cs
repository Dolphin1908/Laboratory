using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class MongoStorageAttribute : Attribute
    {
        public string DatabaseName { get; }
        public string CollectionName { get; }

        public MongoStorageAttribute(string databaseName, string collectionName)
        {
            DatabaseName = databaseName;
            CollectionName = collectionName;
        }
    }
}
