angular.module('AndrewEhloOrg.TestN')
    .controller('AndrewEhloOrg.TestN.helloWorldController', ['$scope', 'AndrewEhloOrg.TestN.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestN';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestN.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
