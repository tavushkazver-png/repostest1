using System;
using System.Collections.Generic;
using BlendIn.Core;

namespace BlendIn.Localization
{
    /// <summary>
    /// Contract for text lookups (spec section 38: accessibility and localization).
    /// Tables are string-keyed; keys live next to the systems that use them
    /// (e.g. event notification keys on RandomEventDefinition).
    /// </summary>
    public interface ILocalizationService : IService
    {
        /// <summary>Currently active locale (IETF tag, e.g. "en", "ru").</summary>
        string CurrentLocale { get; }

        /// <summary>Switches locale; falls back to the default table for missing keys.</summary>
        void SetLocale(string locale);

        /// <summary>Resolves a key; returns the key itself when missing (visible, never silent).</summary>
        string Get(string key);
    }

    /// <summary>
    /// Table-driven implementation over in-memory dictionaries. Phase 8 swaps the
    /// source to serialized tables/CSV without changing this interface.
    /// </summary>
    public sealed class LocalizationService : ILocalizationService, IInitializableService
    {
        private const string DefaultLocale = "en";

        private readonly Dictionary<string, Dictionary<string, string>> _tables =
            new Dictionary<string, Dictionary<string, string>>();

        /// <inheritdoc />
        public string Name => nameof(LocalizationService);

        /// <inheritdoc />
        public string CurrentLocale { get; private set; } = DefaultLocale;

        /// <inheritdoc />
        public void Initialize()
        {
            // Phase 8 loads serialized tables; the default table is empty for now,
            // so Get() returns keys visibly and nothing is silently untranslated.
            _tables[DefaultLocale] = new Dictionary<string, string>();
        }

        /// <inheritdoc />
        public void SetLocale(string locale)
        {
            if (string.IsNullOrWhiteSpace(locale))
                throw new ArgumentException("Locale is empty.", nameof(locale));
            CurrentLocale = locale;
        }

        /// <summary>Adds or overrides a translation (editor tooling and tests).</summary>
        public void AddEntry(string locale, string key, string value)
        {
            if (string.IsNullOrWhiteSpace(locale))
                throw new ArgumentException("Locale is empty.", nameof(locale));
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key is empty.", nameof(key));

            if (!_tables.TryGetValue(locale, out Dictionary<string, string> table))
            {
                table = new Dictionary<string, string>();
                _tables[locale] = table;
            }
            table[key] = value;
        }

        /// <inheritdoc />
        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key is empty.", nameof(key));
            if (_tables.TryGetValue(CurrentLocale, out Dictionary<string, string> table)
                && table.TryGetValue(key, out string value))
                return value;
            if (_tables.TryGetValue(DefaultLocale, out table)
                && table.TryGetValue(key, out value))
                return value;
            return key; // Visible fallback: missing key is its own warning.
        }
    }
}
