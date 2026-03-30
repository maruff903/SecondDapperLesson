using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;
using Infrastructure.Services;

var service = new StatisticService();


var users = service.GetUsersOrderedByRegistration();


var likes = service.GetLikesCount(1);

