using Microsoft.Extensions.Logging;
using Moq;
using stackoverflow_api.Presentation.Controllers;
using System;
using System.Collections.Generic;
using System.Text;

namespace unitTests.controllers
{
    public class StackoverflowControllerTests
    {
        private readonly Mock<ILogger<StackoverflowController>> _loggerMock;
        private readonly StackoverflowController _controller;
        public StackoverflowControllerTests() {
            // instantiate the controller here
            _loggerMock = new Mock<ILogger<StackoverflowController>>();
            _controller = new StackoverflowController(_loggerMock.Object);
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
