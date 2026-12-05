using System.Collections.Generic;
using FlaUI.Core.AutomationElements;
using Assignment.Tests.UI.Infrastructure;

namespace Assignment.Tests.UI.Pages
{
    /// <summary>
    /// Elementi se traže po AutomationId-ju. Pretraga celog prozora traje ~200 ms, pa Page Object pamti
    /// pronađene kontrole ekrana. Novi Page Object se pravi pri svakom otvaranju ekrana, pa reference ne zastarevaju.
    /// </summary>
    internal abstract class PageBase
    {
        private readonly Dictionary<string, AutomationElement> _elements = new Dictionary<string, AutomationElement>();

        protected PageBase(Window window)
        {
            Window = window;
        }

        protected Window Window { get; }

        /// <summary>Trenutno stanje ekrana, bez pamćenja (npr. da li je neki ekran prikazan).</summary>
        protected AutomationElement Find(string automationId)
        {
            return Window.FindFirstDescendant(cf => cf.ByAutomationId(automationId));
        }

        /// <summary>Kontrola koja mora da postoji na ovom ekranu; čeka je ako se još nije pojavila.</summary>
        protected AutomationElement Require(string automationId)
        {
            if (!_elements.TryGetValue(automationId, out AutomationElement element))
            {
                element = UiWait.ForValue(() => Find(automationId), $"element '{automationId}' nije pronađen");
                _elements[automationId] = element;
            }

            return element;
        }
    }
}
