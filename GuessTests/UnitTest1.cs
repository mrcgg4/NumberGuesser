using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using GuessTheNumber.ClassFolder;

namespace GuessTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void GameLogic_CorrectGuess_ReturrnsCorrect()
        {
            GameLogic game = new GameLogic(10, 5);

            string excepted = "Correct";
            string actual = game.Guess(5);
            Assert.AreEqual(excepted, actual);
        }
        [TestMethod]
        public void GameLogic_HigherGuess_ReturnsHigher()
        {
            GameLogic game = new GameLogic(10, 5);
            string excepted = "Higher";
            string actual = game.Guess(2);
            Assert.AreEqual(excepted, actual);
        }
        [TestMethod]
        public void GameLogic_LowerGuess_ReturnsLower()
        {
            GameLogic game = new GameLogic(10, 5);
            string excepted = "Lower";
            string actual = game.Guess(8);
            Assert.AreEqual(excepted, actual);
        }
        [TestMethod]
        public void GameLogic_NumberHigherThenMax_ReturnsIncorrect()
        {
            GameLogic game = new GameLogic(10, 5);
            string excepted = "Incorrect";
            string actual = game.Guess(15);
            Assert.AreEqual(excepted, actual);
        }
        [TestMethod]    
        public void GameLogic_NumberBelowZero_ReturnsIncorrect()
        {
            GameLogic game = new GameLogic(10, 5);
            string excepted = "Incorrect";
            string actual = game.Guess(0);
            Assert.AreEqual(excepted, actual);
        }
        [TestMethod]
        public void GameLogic_IncreaseAttemptsOnTry()
        {
            GameLogic game = new GameLogic(10, 5);
            game.Guess(2);
            game.Guess(1);
            Assert.AreEqual(2, game.Attempts);
        }
        [TestMethod]
        public void GameLogic_DoesNotIncreaseAttemptsOnInvalidTry()
        {
            GameLogic game = new GameLogic(10, 5);
            game.Guess(2);
            game.Guess(15);
            Assert.AreEqual(1, game.Attempts);
        }
    } }
