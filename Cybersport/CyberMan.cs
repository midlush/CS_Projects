
namespace Cybersport
{
   public class CyberMan
    {
        public string name;
        public string team;
        public int maps;
        public int fpower;
        public double kd;
        public int earning;
        public string state;
        public string role;
        public CyberMan(string[] arr)
        {
            this.name = arr[0];
            this.team = arr[1];
            this.maps = Convert.ToInt32(arr[2]);
            this.fpower = Convert.ToInt32(arr[3]);
            this.kd = Convert.ToDouble(arr[4]);
            this.earning = Convert.ToInt32(arr[5]);
            this.state = arr[6];
            this.role = arr[7];
        }

        public override string ToString()
        {
            return $"Ник: {this.name}\nКоманда: {this.team}\nКарты: {this.maps}\n" +
                $"Фаерпауэр: {this.fpower}\nКД: {this.kd}\nИрнинг: {this.earning}\n" +
                $"Статус: {this.state}\nРоль: {this.role}\n";
        }
    }
}
