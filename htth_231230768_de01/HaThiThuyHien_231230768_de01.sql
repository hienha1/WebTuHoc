create database HaThiThuyHien_231230768_de01
go

use HaThiThuyHien_231230768_de01

create table HtthComputer (
htthComId int identity(1,1) primary key,
htthComName nvarchar(200) not null,
htthComPrice decimal(10,2) not null,
htthComImage nvarchar(255),
htthComStatus bit);

insert into HtthComputer(htthComName, htthComPrice, htthComImage, htthComStatus) values
(N'Máy tính Dell', 15000000, 'D:\WebTuHoc\htth_231230768_de01\htth_231230768_de01\wwwroot\images\dell.jfif', 1),
(N'Máy tính Acer', 18000000, 'D:\WebTuHoc\htth_231230768_de01\htth_231230768_de01\wwwroot\images\acer.jfif', 0),
(N'Máy tính HP', 20000000, 'D:\WebTuHoc\htth_231230768_de01\htth_231230768_de01\wwwroot\images\hp.jfif', 1);
