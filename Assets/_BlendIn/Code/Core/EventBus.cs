using System;
using System.Collections.Generic;

namespace BlendIn.Core
{
    /// <summary>Contract for the typed publish/subscribe bus used to decouple services.</summary>
    public interface IEventBus
    {
        /// <summary>Subscribes <paramref name="handler"/> to messages of type <typeparamref name="T"/>.</summary>
        void Subscribe<T>(Action<T> handler) where T : struct;

        /// <summary>Removes a previously added subscription; safe to call for unknown handlers.</summary>
        void Unsubscribe<T>(Action<T> handler) where T : struct;

        /// <summary>Delivers <paramref name="message"/> to every current subscriber, in subscription order.</summary>
        void Publish<T>(T message) where T : struct;
    }

    /// <summary>
    /// Lightweight typed pub/sub. Values (structs) only, so publishing never allocates a
    /// class per message. An instance is owned by the bootstrap — not a static global.
    /// </summary>
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers =
            new Dictionary<Type, List<Delegate>>();

        /// <inheritdoc />
        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (!_handlers.TryGetValue(typeof(T), out List<Delegate> list))
            {
                list = new List<Delegate>();
                _handlers[typeof(T)] = list;
            }
            if (!list.Contains(handler))
                list.Add(handler);
        }

        /// <inheritdoc />
        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (_handlers.TryGetValue(typeof(T), out List<Delegate> list))
            {
                list.Remove(handler);
                if (list.Count == 0) _handlers.Remove(typeof(T));
            }
        }

        /// <inheritdoc />
        public void Publish<T>(T message) where T : struct
        {
            if (!_handlers.TryGetValue(typeof(T), out List<Delegate> list))
                return;
            // Snapshot: a handler may subscribe/unsubscribe during delivery.
            Delegate[] snapshot = list.ToArray();
            foreach (Delegate handler in snapshot)
                ((Action<T>)handler)(message);
        }
    }
}
