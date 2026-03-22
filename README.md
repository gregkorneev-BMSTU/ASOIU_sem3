# 📊 [ASOIU Seminar 3 — Реляционная алгебра (C#)](https://github.com/ugapanyuk/course-architecture/blob/main/seminars/seminar3.pdf)

Проект содержит **две реализации реляционных операций**:

1. 🔹 SQLite версия (через SQL)
2. 🔹 CSV версия (собственная реализация без СУБД)

---

# 📂 Структура проекта
``` bash
ASOIU_sem3/
├── Seminar3/        # SQLite реализация
│   ├── Program.cs
│   ├── dev.csv
│   ├── dep.csv
│
├── Seminar3_Csv/    # Реализация на чистом C#
│   ├── Program.cs
```
---

# 🚀 Реализация 1 — SQLite

## 📌 Описание

- Используется Microsoft.Data.Sqlite
- CSV загружается в базу данных
- Операции выполняются через SQL

## ▶️ Запуск
``` bash
cd Seminar3
dotnet run
```

---

## 📊 Операции

- Projection
- Where
- Join
- GroupAvg

---

# 🚀 Реализация 2 — CSV

## 📌 Описание

- Без СУБД
- Работа напрямую с CSV
- Своя мини-СУБД

---

## ▶️ Запуск

```bash
cd ./Seminar3_Csv &&
dotnet run projection dev_name < ../Seminar3/dev.csv && echo "-----" && \
dotnet run where dep_id 2 < ../Seminar3/dev.csv && echo "-----" && \
dotnet run join dep_id dep_id ../Seminar3/dep.csv < ../Seminar3/dev.csv && echo "-----" && \
dotnet run groupavg dep_id dev_commits < ../Seminar3/dev.csv
```

### Projection

```bash
dotnet run projection dev_name < ../Seminar3/dev.csv
```

### Where
```bash
dotnet run where dep_id 2 < ../Seminar3/dev.csv
```

### Join
```bash
dotnet run join dep_id dep_id ../Seminar3/dep.csv < ../Seminar3/dev.csv
```

### GroupAvg
```bash
dotnet run groupavg dep_id dev_commits < ../Seminar3/dev.csv
```

---
# 👨‍💻 Автор
[Григорий Корнеев ИУ5-24Б](https://github.com/gregkorneev-BMSTU)

[Репозиторий курса АСОИУ](https://github.com/gregkorneev-BMSTU/ASOIU)
