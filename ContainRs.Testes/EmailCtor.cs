using ContainRs.Domain.Models.ValuesObjects;

namespace ContainRs.Testes
{
    public class EmailCtor
    {
        [Fact]
        public void Deve_Retornar_Exception()
        {
            //Arrange
            var input = "teste.com";

            //Act

            //Assert
            Assert.Throws<ArgumentException>(() => new Email(input));
        }
    }
}