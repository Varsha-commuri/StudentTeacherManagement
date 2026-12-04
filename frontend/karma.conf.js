
module.exports = function (config) {
    config.set({
        basePath: '..',

        frameworks: ['jasmine'],

        files: [
            'frontend/node_modules/angular/angular.js',
            'frontend/node_modules/angular-mocks/angular-mocks.js',
            'src/StudentTeacher.Api/wwwroot/js/app.js',
            'frontend/tests/**/*.spec.js'
        ],

        exclude: [],

        preprocessors: {},

        reporters: ['progress'],

        browsers: ['ChromeHeadless'],

        singleRun: true
    });
};
