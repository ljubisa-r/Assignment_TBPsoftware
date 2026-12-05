using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoListViewModelTests
    {
        [TestMethod]
        public void Constructor_CreatesSubmitViewModel()
        {
            // Arrange + Act
            var viewModel = new ToDoListViewModel();

            // Assert
            Assert.IsNotNull(viewModel.ToDoSubmitViewModel);
        }
    }
}
