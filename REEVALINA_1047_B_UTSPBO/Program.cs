//Sebuah bioskop bernama OOPCinema membutuhkan program
//untuk melayani pembelian tiket penonton.
//Bioskop ini memiliki dua jenis studio,
//dan sistem harus dapat menghitung total harga tiket sesuai
//dengan jenis studio yang dipilih penonton.
//Anda diminta untuk merancang program berbasis OOP
//dengan syarat yang harus dipenuhi sebagai berikut: 

//1. Encapsulation
//Buatlah kelas TiketBioskop yang memiliki
//atribut yang harus bersifat private:
//○ namaPenonton
//○ idBooking
//○ judulFilm
//Sediakan getter dan setter agar data dapat diakses dengan aman.
//Tambahkan metode tampilInfo() untuk menampilkan informasi penonton. 



using System.Collections.Generic;
using System;
using System.Runtime.InteropServices.Marshalling;
namespace REEVALINA_1047_C_UTSPBO;


class TiketBioskop
{
    private string TiketBioskop.namaPenonton { get; set; }


    private int TiketBioskop.idBooking { get; set; }


    private string TiketBioskop.judulFilm { get; }



    public virtual void ()
        { private string "Nama" [namaPenonton], int [idBookig], string "judul film" + [judulFilm]


        Console.ReadLine


        
}


//2. Inheritance
//Buatlah dua kelas turunan dari TiketBioskop, yaitu:
//○ TiketReguler yaitu tiket bioskop standar.
//○ TiketPremiere yaitu tiket bioskop dengan fasilitas VIP.
//Masing-masing kelas memiliki atribut tambahan:
//○ TiketReguler: hargaTiket
//○ TiketPremiere: hargaTiket, biayaLounge
//Gunakan konsep pewarisan untuk mengambil atribut dasar dari TiketBioskop. 

class TiketReguler : TiketBioskop
{
    public void TiketReguler();
        : base { }
    Console.WriteLine
}
class TiketPremiere: TiketBioskop
{
    public void TiketPremiere();
        : base { }
    Console.WriteLine


}
//3. Polymorphism
//Tambahkan metode hitungTotalHarga() yang didefinisikan
//di kelas induk TiketBioskop (sebagai metode abstrak).
//Override metode tersebut pada kelas turunan dengan rumus berbeda:
//○ TiketReguler: total = jumlahTiket × hargaTiket
//○ TiketPremiere: total = (jumlahTiket × hargaTiket) + biayaLounge 


//4. Abstraction
//Jadikan kelas TiketBioskop sebagai kelas abstrak
//agar tidak bisa diinstansiasi langsung.
//Kelas ini harus memiliki:
//○ Metode abstrak hitungTotalHarga()
//○ Metode umum tampilInfo() 

class TiketBioskop
{
    private abstract class TiketBioskop
}