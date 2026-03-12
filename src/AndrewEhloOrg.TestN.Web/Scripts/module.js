// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestN';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestNState', {
                    url: '/test-n',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestN.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestN)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-n',
                icon: 'fa fa-cube',
                title: 'TestN',
                priority: 100,
                action: function () { $state.go('workspace.TestNState'); },
                permission: 'test-n:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
