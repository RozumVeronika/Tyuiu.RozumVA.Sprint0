using Tyuiu.RozumVA.Sprint0.Task2.V0.Lib;
namespace Tyuiu.RozumVA.Sprint0.Task2.V0.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckGetMessageValid()
    {
        var name = "Вероника";
        var res = DataService.GetMessage(name);
        Assert.AreEqual("Привет, Вероника", res);
    }
}
