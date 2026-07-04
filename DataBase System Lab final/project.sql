create database StudentDB;
use StudentDB;
create table Studenta(
    student_id int primary key,
    fullname VARCHAR(50) not null,
    major VARCHAR(50) not null,
    gpa float
);
select*from Studenta;


