using System;
using System.Collections.Generic;
using UnityEngine;

namespace InterviewTasks.Advanced.Quests
{
    public interface IQuestHandler
    {
        void Handle(string payload);
    }

    public sealed class CollectQuestHandler : IQuestHandler
    {
        public void Handle(string payload)
        {
            Debug.Log("Collect: " + payload);
        }
    }

    [Serializable]
    public sealed class QuestEntry
    {
        public string Handler;
        public string Payload;
    }

    [Serializable]
    public sealed class QuestList
    {
        public List<QuestEntry> Quests = new List<QuestEntry>();
    }

    public sealed class QuestHandlerFactory
    {
        private const string HandlersNamespace = "InterviewTasks.Advanced.Quests.";

        public IQuestHandler Create(string handlerName)
        {
            Type type = Type.GetType(HandlersNamespace + handlerName);
            object instance = Activator.CreateInstance(type);

            return (IQuestHandler)instance;
        }
    }

    public sealed class QuestRunner
    {
        private readonly QuestHandlerFactory _factory = new QuestHandlerFactory();

        public void Run(string remoteJson)
        {
            QuestList list = JsonUtility.FromJson<QuestList>(remoteJson);

            foreach (QuestEntry entry in list.Quests)
            {
                IQuestHandler handler = _factory.Create(entry.Handler);
                handler.Handle(entry.Payload);
            }
        }
    }
}
