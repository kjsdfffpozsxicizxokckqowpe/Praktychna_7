# Практична робота №7

## Тема

Робота зі структурами.

## Виконано

Створено обов'язкові структури `Point`, `GradeRecord`, `StudentRecord`, `ComplexNumber`. Вони реалізують `IEquatable<T>`, перевизначають `Equals(object)`, `GetHashCode()`, оператори `==` і `!=`, мають `ToString()` і `Deconstruct()`. Там, де дані не потребують зміни після створення, використано `readonly struct`.

У класі `Student` додано метод `GetRecord()`, який повертає легковаговий `StudentRecord`. У `StudentGroup` додано історію оцінок через масиви структур, лабораторні місця `Point[]`, методи `OptimizeStorage()` і `GetAllRecords()`.

Створено `PerformanceTest`, який формує масив `StudentRecord[]` і масив `Student[]`, вимірює час заповнення, сортування, пошуку та показує приблизне використання пам'яті.

Індивідуальний варіант 1 виконано структурою `DateRange` з операторами `>`, `<`, `==`, `!=` і методом `Overlaps()`.

## Висновки

`class` є reference type, тому змінна зберігає посилання на об'єкт у керованій купі. `struct` є value type, тому значення копіюється при присвоєнні. Структури доречні для невеликих незмінних об'єктів даних: координат, оцінок, записів, діапазонів дат.

`readonly struct` зменшує ризик випадкових змін і робить намір коду очевидним. `IEquatable<T>` дозволяє порівнювати значення без зайвого boxing, а `GetHashCode()` потрібен для коректної роботи в колекціях.

## Git

Репозиторій: https://github.com/kjsdfffpozsxicizxokckqowpe/Praktychna_7

За методичкою створено гілки `develop`, `feature/structs-core`, `feature/point-grade-structures`, `feature/performance-testing`, `feature/studentrecord-integration`, `feature/group-optimization`, `feature/menu-structures`, `feature/variant-1`, `refactor/structs-cleanup` і тег `v7.0`.

Для перевірки історії:

```bash
git log --oneline --graph --all
```
