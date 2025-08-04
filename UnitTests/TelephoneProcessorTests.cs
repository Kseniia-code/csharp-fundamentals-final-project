using System.Linq;
using Castle.Core.Logging;
using FinalProject;
using FinalProject.IO;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Testing.Platform.Logging;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Utilities;
using Moq;

namespace UnitTests
{
    [TestClass]
    public sealed class TelephoneProcessorTests
    {
        private List<Mock<ITelephoneReader>> readersMock;
        private Mock<ITelephoneWriter> writerMock;

        private TelephoneProcessor processor;


        [TestMethod]
        public void Process_NoSuitableReaderForGivenFiles_DoesNotCallReadAndWrite()
        {
            // Arrange
            writerMock = new Mock<ITelephoneWriter>();
            readersMock = new List<Mock<ITelephoneReader>>();

            var readerMock = new Mock<ITelephoneReader>();
            readersMock.Add(readerMock);

            var testFile = @"C:\TestPath\Phones.sometype";
            var testFiles = new string[] { testFile };
            var outputDirectory = @"C:\TestPath\Output";

            readerMock.Setup(x => x.CanRead(testFile))
                .Returns(false);

            processor = new TelephoneProcessor(readersMock.Select(readerMock => readerMock.Object).ToList(), 
                writerMock.Object, new NullLogger<TelephoneProcessor>());

            // Act
            processor.Process(testFiles, outputDirectory);

            // Assert
            readerMock.Verify(reader => reader.CanRead(testFile), Times.Once);
            readerMock.Verify(reader => reader.Read(testFile), Times.Never);
            writerMock.Verify(writer => writer.Write(It.IsAny<List<ITelephone>>(), outputDirectory), Times.Never);
        }

        [TestMethod]
        public void Process_HappyPath_CallReadAndWrite()
        {
            // Arrange
            writerMock = new Mock<ITelephoneWriter>();
            readersMock = new List<Mock<ITelephoneReader>>();

            var readerMock = new Mock<ITelephoneReader>();
            readersMock.Add(readerMock);

            var testFile = @"C:\TestPath\Phones.json";
            var testFiles = new string[] { testFile };
            var outputDirectory = @"C:\TestPath\Output";

            readerMock.Setup(x => x.CanRead(testFile))
                .Returns(true);

            var mobilePhone = new MobilePhone
            {
                Name = "TestName",
                Company = "TestCompany",
                Color = "TestColor",
                Price = 123.0,
                MemoryCapacity = 1024
            };
            var telephonesFromFile = new ITelephone[] { mobilePhone };

            readerMock.Setup(x => x.Read(testFile))
                .Returns(telephonesFromFile);

            processor = new TelephoneProcessor(readersMock.Select(readerMock => readerMock.Object).ToList(),
                writerMock.Object, new NullLogger<TelephoneProcessor>());

            // Act
            processor.Process(testFiles, outputDirectory);

            // Assert
            readerMock.Verify(reader => reader.CanRead(testFile), Times.Once);
            readerMock.Verify(reader => reader.Read(testFile), Times.Once);
            writerMock.Verify(writer => writer.Write(
                It.Is<List<ITelephone>>(phones => phones.Contains(mobilePhone)), outputDirectory), 
                Times.Once);
        }
    }
}
