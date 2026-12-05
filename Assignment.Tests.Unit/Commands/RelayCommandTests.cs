using System;
using Assignment.Commands;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Unit.Commands
{
    [TestClass]
    [TestCategory("Unit")]
    public class RelayCommandTests
    {
        [TestMethod]
        public void Constructor_WhenExecuteIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            Action<object> execute = null;

            // Act + Assert
            ArgumentNullException exception = Assert.ThrowsExactly<ArgumentNullException>(() => new RelayCommand(execute));
            Assert.AreEqual("execute", exception.ParamName);
        }

        [TestMethod]
        public void Execute_WhenCalled_InvokesActionWithParameter()
        {
            // Arrange
            object received = null;
            var parameter = new object();
            var command = new RelayCommand(p => received = p);

            // Act
            command.Execute(parameter);

            // Assert
            Assert.AreSame(parameter, received);
        }

        [TestMethod]
        public void CanExecute_WhenNoPredicate_ReturnsTrue()
        {
            // Arrange
            var command = new RelayCommand(_ => { });

            // Act
            bool result = command.CanExecute(null);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void CanExecute_WhenPredicateReturns_ReturnsSameValue(bool predicateResult)
        {
            // Arrange
            var command = new RelayCommand(_ => { }, _ => predicateResult);

            // Act
            bool result = command.CanExecute(null);

            // Assert
            Assert.AreEqual(predicateResult, result);
        }

        [TestMethod]
        public void CanExecute_WhenCalled_PassesParameterToPredicate()
        {
            // Arrange
            object received = null;
            var parameter = new object();
            var command = new RelayCommand(_ => { }, p =>
            {
                received = p;
                return true;
            });

            // Act
            command.CanExecute(parameter);

            // Assert
            Assert.AreSame(parameter, received);
        }
    }
}
