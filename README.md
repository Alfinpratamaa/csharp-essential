# CSharpEssential - Pembelajaran Dasar C#

![.NET Version](https://img.shields.io/badge/.NET-8.0-blue)
![License](https://img.shields.io/badge/license-MIT-green)

Project ini adalah aplikasi console C# yang dirancang untuk pembelajaran konsep-konsep dasar pemrograman C# dengan cara yang mudah dipahami dan interaktif.

## 📋 Deskripsi

CSharpEssential adalah aplikasi console berbasis .NET 8 yang menyediakan contoh-contoh runnable untuk setiap konsep dasar pemrograman C#. Setiap konsep dipisahkan dalam file terpisah untuk memudahkan pembelajaran dan pemahaman.

## 🚀 Cara Menjalankan

### Prerequisites
- .NET 8 SDK atau lebih baru ([Download di sini](https://dotnet.microsoft.com/download))

### Menjalankan Aplikasi

1. Clone repository ini:
```bash
git clone https://github.com/Alfinpratamaa/csharp-essential.git
cd csharp-essential
```

2. Jalankan aplikasi:
```bash
dotnet run
```

3. Pilih menu yang ingin dipelajari dengan memasukkan nomor (1-10)

### Build Project

Untuk build project:
```bash
dotnet build
```

## 📁 Struktur Project

```
CSharpEssential/
├─ src/
│   ├─ Variables.cs           # Tipe data dan variabel
│   ├─ Conditional.cs         # If, else, switch-case
│   ├─ Loop.cs                # For, while, foreach
│   ├─ Function.cs            # Method dengan parameter dan return value
│   ├─ ArrayList.cs           # Array dan List<T>
│   ├─ ClassObject.cs         # Class dan Object
│   ├─ Inheritance.cs         # Inheritance dan Polymorphism
│   ├─ InterfaceExample.cs    # Interface dan implementasinya
│   ├─ ExceptionHandling.cs   # Try-catch-finally
│   └─ FileIO.cs              # File input/output operations
├─ Program.cs                 # Menu utama aplikasi
├─ CSharpEssential.csproj     # Project file
└─ README.md                  # Dokumentasi
```

## 📚 Penjelasan Setiap File

### 1. Variables.cs
**Konsep yang dipelajari:**
- Tipe data primitif (int, double, decimal, bool, char, string)
- Deklarasi variabel
- Konstanta (const)
- Type inference (var)
- Operasi matematika dasar

**Contoh output:**
```
Nama: Alfin
Umur: 25 tahun
Gaji: Rp 5,000,000.50
```

### 2. Conditional.cs
**Konsep yang dipelajari:**
- If-else statement
- Else-if chain
- Ternary operator (? :)
- Switch-case statement
- Switch expression (C# 8.0+)

**Contoh output:**
```
Nilai 85: Grade B - Good!
Umur 20: Dewasa
Senin: Semangat awal minggu!
```

### 3. Loop.cs
**Konsep yang dipelajari:**
- For loop
- While loop
- Do-while loop
- Foreach loop
- Nested loop
- Break dan Continue

**Contoh output:**
```
Iterasi ke-1
Iterasi ke-2
...
- Apel
- Mangga
```

### 4. Function.cs
**Konsep yang dipelajari:**
- Function tanpa parameter
- Function dengan parameter
- Return value
- Multiple parameters
- Default parameter
- Out parameter
- Ref parameter
- Expression-bodied function

**Contoh output:**
```
Selamat datang di C# Essential!
10 + 5 = 15
17 / 5 = 3 sisa 2
```

### 5. ArrayList.cs
**Konsep yang dipelajari:**
- Array (fixed size)
- Array initialization
- Multi-dimensional array
- List<T> (dynamic size)
- List operations (Add, Remove, Sort, Contains, IndexOf)

**Contoh output:**
```
Panjang array: 5
Elemen pertama: 10
Jumlah kota: 3
Skor awal: 85, 90, 75, 95, 80
```

### 6. ClassObject.cs
**Konsep yang dipelajari:**
- Class declaration
- Object creation
- Properties (getter/setter)
- Constructor
- Object initializer
- Encapsulation
- Static members

**Contoh output:**
```
Halo, nama saya Alfin, umur 25 tahun, dari Jakarta
Mobil: Toyota Avanza (2022)
Deposit Rp 1,000,000.00 berhasil
```

### 7. Inheritance.cs
**Konsep yang dipelajari:**
- Base class dan derived class
- Method overriding (virtual/override)
- Polymorphism
- Abstract class
- Constructor inheritance (base keyword)

**Contoh output:**
```
Buddy menggonggong: Woof! Woof!
Whiskers mengeong: Meow! Meow!
Circle - Area: 78.54
```

### 8. InterfaceExample.cs
**Konsep yang dipelajari:**
- Interface declaration
- Interface implementation
- Multiple interfaces
- Interface polymorphism
- Interface dengan properties

**Contoh output:**
```
Circle - Area: 78.54, Perimeter: 31.42
Printing: Hello World
Processing Credit Card payment: Rp 150,000.00
```

### 9. ExceptionHandling.cs
**Konsep yang dipelajari:**
- Try-catch block
- Multiple catch blocks
- Finally block
- Throwing exceptions
- Custom exception class
- Safe parsing (TryParse)
- Null reference handling

**Contoh output:**
```
Error: Index was outside the bounds of the array.
Format Error: Input string was not in a correct format.
Finally block: Membersihkan resource...
```

### 10. FileIO.cs
**Konsep yang dipelajari:**
- Write text to file
- Read text from file
- Append to file
- Read line by line
- File operations (Copy, Exists)
- Directory operations
- File info

**Contoh output:**
```
File ditulis: /path/to/example.txt
Isi file:
Hello, C# File IO!
Ini adalah baris kedua.
```

## 🎯 Fitur

- ✅ Menu interaktif yang mudah digunakan
- ✅ Contoh code yang runnable dan mudah dipahami
- ✅ Setiap konsep terpisah dalam file berbeda
- ✅ Output yang informatif dan jelas
- ✅ Dokumentasi lengkap dengan komentar
- ✅ Support .NET 8

## 🛠️ Teknologi

- **Framework**: .NET 8
- **Bahasa**: C# 12
- **Type**: Console Application

## 📖 Cara Belajar

1. Jalankan aplikasi dengan `dotnet run`
2. Pilih topik yang ingin dipelajari dari menu
3. Perhatikan output yang dihasilkan
4. Buka file source code yang sesuai di folder `src/`
5. Pelajari implementasi code dan komentar yang ada
6. Modifikasi code untuk eksperimen lebih lanjut
7. Jalankan ulang untuk melihat perubahan

## 🤝 Kontribusi

Kontribusi sangat diterima! Jika Anda ingin menambahkan contoh atau memperbaiki dokumentasi:

1. Fork repository ini
2. Buat branch baru (`git checkout -b feature/AmazingFeature`)
3. Commit perubahan (`git commit -m 'Add some AmazingFeature'`)
4. Push ke branch (`git push origin feature/AmazingFeature`)
5. Buat Pull Request

## 📝 License

Project ini dibuat untuk tujuan pembelajaran dan dapat digunakan secara bebas.

## 👨‍💻 Author

**Alfin Pratama**

## 📧 Kontak

Jika ada pertanyaan atau saran, silakan buat issue di repository ini.

---

**Happy Learning! 🚀**