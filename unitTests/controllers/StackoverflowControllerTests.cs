using stackoverflow_api.Presentation.Controllers;
using System;
using System.Collections.Generic;
using System.Text;

namespace unitTests.controllers
{
    public class StackoverflowControllerTests
    {
        private readonly StackoverflowController _controller;
        public StackoverflowControllerTests() {
            // instantiate the controller here
            _controller = new StackoverflowController();
        }

        [Fact]
        public void Get_ReturnsExpectedValues()
        {
            // Arrange

            // Act
            var result = _controller.Get();
            // Assert
            Assert.Equal(new string[] { "value1", "value2" }, result);
        }

        [Fact]
        public void Get_Returnsvalue_OK()
        {
            // Arrange

            // Act
            var result = _controller.Get(1);
            // Assert
            Assert.Equal("value", result);
        }
    }
}
