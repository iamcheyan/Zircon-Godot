using MirDB;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace Library.MirDB
{
    internal class DBRelationship
    {
        public Type Type { get; set; }
        public ConcurrentDictionary<int, DBRelationshipTargets> LinkTargets = new ConcurrentDictionary<int, DBRelationshipTargets>();

        public DBRelationship(Type type)
        {
            Type = type;
        }

        public void ConsumeKeys(Session session)
        {

            foreach (KeyValuePair<int, DBRelationshipTargets> pair in LinkTargets)
            {
                DBObject linkOb = session.GetObject(Type, pair.Key);

                foreach (KeyValuePair<PropertyInfo, ConcurrentQueue<DBObject>> target in pair.Value.PropertyTargets)
                {
                    while (!target.Value.IsEmpty)
                    {
                        if (!target.Value.TryDequeue(out DBObject targetOb)) continue;

                        target.Key.SetValue(targetOb, linkOb);
                    }
                }
                pair.Value.PropertyTargets.Clear();
            }
            LinkTargets.Clear();

        }
    }

    internal class DBRelationshipTargets
    {
        public ConcurrentDictionary<PropertyInfo, ConcurrentQueue<DBObject>> PropertyTargets = new ConcurrentDictionary<PropertyInfo, ConcurrentQueue<DBObject>>();
    }
}
