using SmartCart.Models;

namespace SmartCart.NUnit.Tests.Models
{
    public class UserModelTest
    {
        private UserModel user = null!;

        [SetUp]
        public void Setup()
        {
            user = new UserModel();
        }

        [TearDown]
        public void TearDown()
        {
            // clean resources
        }

        [Test, Category("Email")]
        [TestCase("firstname.lastname@example.com")]
        [TestCase("email@subdomain.example.com")]
        [TestCase("1234567890@example.com")]
        [TestCase("email@example-one.com")]
        [TestCase("_email_@example.com")]
        [TestCase("email@example.com")]
        public void IsValidEmail_ValidEmail_ReturnTrue(string email)
        {
            // arrange

            // act
            bool result = user.IsValidEmail(email, out string? message);

            // assert
            Assert.That(result, Is.True);

            // log
            TestContext.Out.WriteLine($"result: email is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Email")]
        [TestCase("plainaddress")]
        [TestCase("#@%^%#$@#$@#.com")]
        [TestCase("@example.com")]
        [TestCase("Joe Smith <email@example.com>")]
        [TestCase("email.example.com")]
        [TestCase(".email@example..com")]
        public void IsValidEmail_InvalidEmail_ReturnFalse(string email)
        {
            // arrange

            // act
            bool result = user.IsValidEmail(email, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: email is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Email")]
        public void IsValidEmail_NullEmail_ReturnFalse()
        {
            // arrange
            string? email = null;

            // act
            bool result = user.IsValidEmail(email, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: email is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Email")]
        public void IsValidEmail_EmptyEmail_ReturnFalse()
        {
            // arrange
            string email = string.Empty;

            // act
            bool result = user.IsValidEmail(email, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: email is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Email")]
        public void IsValidEmail_WhiteSpaceEmail_ReturnFalse()
        {
            // arrange
            string email = " ";

            // act
            bool result = user.IsValidEmail(email, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: email is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Password")]
        [TestCase("}o]M#^~6")]
        [TestCase("IDOsrzC{9~")]
        [TestCase("SZ4D'-qQZ)57")]
        [TestCase("SLtDn'k39(~(f")]
        [TestCase("Kl~nzr,bO2[!UUd")]
        [TestCase("vfLD,S]4q2eI@VhZ")]
        public void IsValidPassword_ValidPassword_ReturnTrue(string password)
        {
            // arrange

            // act
            bool result = user.IsValidPassword(password, out string? message);

            // assert
            Assert.That(result, Is.True);

            // log
            TestContext.Out.WriteLine($"result: password is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Password")]
        [TestCase("Q.r9s")]
        [TestCase("}kua[,ldb")]
        [TestCase("}P_0V,)#F+1")]
        [TestCase("S&_,Bt&w'}EK")]
        [TestCase("QtqDiPvfNsg4mL")]
        [TestCase("O#bs=M[ThbaU1sqf'")]
        public void IsValidPassword_InvalidPassword_ReturnFalse(string password)
        {
            // arrange

            // act
            bool result = user.IsValidPassword(password, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: password is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Password")]
        public void IsValidPassword_NullPassword_ReturnFalse()
        {
            // arrange
            string? password = null;

            // act
            bool result = user.IsValidPassword(password, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: password is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Password")]
        public void IsValidPassword_EmptyPassword_ReturnFalse()
        {
            // arrange
            string? password = string.Empty;

            // act
            bool result = user.IsValidPassword(password, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: password is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Password")]
        public void IsValidPassword_WhiteSpacePassword_ReturnFalse()
        {
            // arrange
            string password = " ";

            // act
            bool result = user.IsValidPassword(password, out string? message);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: password is {(result ? "valid" : "invalid")}");
            if (message != null)
                TestContext.Out.WriteLine($"message: {message}");
        }

        [Test, Category("Birthdate")]
        [TestCase("2005-2-9", 18)]
        [TestCase("2002-11-23", 18)]
        [TestCase("1995-7-13", 18)]
        [TestCase("1991-9-27", 18)]
        [TestCase("1984-12-4", 18)]
        [TestCase("1979-1-2", 18)]
        public void IsValidBirthdate_ValidBirthdate_ReturnTrue(DateTime birthdate, int minAge)
        {
            // arrange

            // act
            bool result = user.IsValidBirthdate(birthdate, minAge);

            // assert
            Assert.That(result, Is.True);

            // log
            TestContext.Out.WriteLine($"result: birthdate is {(result ? "valid" : "invalid")}");
        }

        [Test, Category("Birthdate")]
        [TestCase("2030-1-2", 18)]
        [TestCase("2026-2-9", 18)]
        [TestCase("2021-11-23", 18)]
        [TestCase("2017-7-13", 18)]
        [TestCase("2012-9-27", 18)]
        [TestCase("2009-12-4", 18)]
        public void IsValidBirthdate_InvalidBirthdate_ReturnFalse(DateTime birthdate, int minAge)
        {
            // arrange

            // act
            bool result = user.IsValidBirthdate(birthdate, minAge);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: birthdate is {(result ? "valid" : "invalid")}");
        }

        [Test, Category("Birthdate")]
        public void IsValidBirthdate_UnassignedBirthdate_ReturnFalse()
        {
            // arrange
            DateTime birthdate = new();
            int minAge = 18;

            // act
            bool result = user.IsValidBirthdate(birthdate, minAge);

            // assert
            Assert.That(result, Is.False);

            // log
            TestContext.Out.WriteLine($"result: birthdate is {(result ? "valid" : "invalid")}");
        }
    }
}
