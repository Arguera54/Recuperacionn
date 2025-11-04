create database Control_inscripciones


create table Alumno (
Carnet int primary key identity, 
Nombres varchar (50),
Apellidos Varchar (50),
Direccion Varchar (50),
Correo Varchar (50),
Telefono int,
Fecha_de_nacimiento date
)


insert into Alumno values 

('Brandon Alexander','Chavez Hiraeta', 'Cuidad delgado','20220514@ricaldone.edu.sv',
25252121, '2008-06-17')



Create table Materia (
Codigo int primary key identity,
Nombre varchar (50),
UV int,
Prerrequisitos varchar (50),
Ciclo varchar (50)
)

insert into Materia values (
 'Matematica',500,'Conocer de calculo','20')




Create table Inscripcion (
Codigo int
foreign key references Materia(Codigo),
Carnet int 
foreign key references Alumno(Carnet),
Matricula varchar (50)
)




drop table Alumno
Select *from Alumno
Select *from Inscripcion
Select *from Materia
drop table Inscripcion