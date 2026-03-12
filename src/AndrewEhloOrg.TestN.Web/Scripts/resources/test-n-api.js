angular.module('AndrewEhloOrg.TestN')
    .factory('AndrewEhloOrg.TestN.webApi', ['$resource', function ($resource) {
        return $resource('api/test-n');
    }]);
