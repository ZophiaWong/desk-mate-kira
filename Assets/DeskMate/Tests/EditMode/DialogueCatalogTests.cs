using NUnit.Framework;
using DeskMate;

namespace DeskMate.Tests
{
    public sealed class DialogueCatalogTests
    {
        [Test]
        public void DefaultCatalogContainsFocusAndMouseLines()
        {
            DialogueCatalog catalog = DialogueCatalog.CreateDefault();

            Assert.AreEqual("开始吧，我坐好了。", catalog.GetLine("focus_started"));
            Assert.AreEqual("完成。休息一下。", catalog.GetLine("focus_completed"));
            Assert.AreEqual("嗯？", catalog.GetLine("mouse_hover"));
            Assert.AreEqual("别戳太多次。", catalog.GetLine("mouse_click"));
            Assert.AreEqual("好了。", catalog.GetLine("drag_end"));
        }

        [Test]
        public void MissingLineReturnsEmptyString()
        {
            DialogueCatalog catalog = DialogueCatalog.CreateDefault();

            Assert.AreEqual(string.Empty, catalog.GetLine("unknown"));
        }
    }
}
