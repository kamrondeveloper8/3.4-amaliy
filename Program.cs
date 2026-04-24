using System;
class Dastur
{
	static void Main()
	{
		//1-vazifa
		// Console.Write("(yur,tushun,sakra,ogiril) buyruq kiriting: ");
		// string buyruq = Console.ReadLine();

		// string buyruqNatija = buyruq.ToLower() switch
		// {
		// 	"yur"     => "robot yuryapdi",
		// 	"tushun"  => "robot tushunyapdi",
		// 	"sakra"   => "robot sakrayapdi",
		// 	"o'giril" => "robot o'girilyapdi",
		// 	_         => "nomalum buyruq"
		// };
		// Console.WriteLine(buyruqNatija);

		// //2-vazifa
		// Console.Write("(olma,banan,anor,gilos) mahsulot nomini kiriting: ");
		// string mahsulot = Console.ReadLine().ToLower();

		// switch (mahsulot)
		// {
		// 	case "olma":
		// 		Console.WriteLine("Narxi: 5000 so'm");
		// 		break;
		// 	case "banan":
		// 		Console.WriteLine("Narxi: 4000 so'm");
		// 		break;
		// 	case "anor":
		// 		Console.WriteLine("Narxi: 3000 so'm");
		// 		break;
		// 	case "gilos":
		// 		Console.WriteLine("Narxi 2000 so'm");
		// 		break;
		// 	default:
		// 		Console.WriteLine("Kechirasiz, bu mahsulot yo'q");
		// 		break;
		// }

		//3-vazifa
		Console.Write("Rang kiriting(qizil, sariq, yashil): ");
		string rang = Console.ReadLine().ToLower();

		string natijaRang = (rang == "qizil")  ? "To'xta!"     :
							(rang == "sariq")  ? "Tayyorlan!"  :
							(rang == "yashil") ? "Yuring!"     :
												 "Nomalum rang";
		Console.WriteLine(natijaRang);

		Console.WriteLine("Yana rang kiriting: ");
		string rang2 = Console.ReadLine().ToLower();

		string natijaRang2 = (rang2 == "qizil")  ? "To'xta!"    :
							 (rang2 == "sariq")  ? "Tayyorlan!" :
							 (rang2 == "yashil") ? "Yuring!"    :
												  "Nomalum rang";

		if (rang == "yashil" && rang2 == "yashil")
		{
			Console.WriteLine("Tez yurmayman!");
		}

		else
		{
			Console.WriteLine(natijaRang2);
		}
 	}
}
