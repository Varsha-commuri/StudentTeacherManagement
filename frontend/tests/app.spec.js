
describe('CampusDesk AngularJS services and controller', function () {
    var $httpBackend, $controller, $compile;
    var AuthService, ApiService, $rootScope;

    beforeEach(module('studentTeacherApp'));

    beforeEach(inject(function (
        _$httpBackend_,
        _$controller_,
        _$compile_,
        _AuthService_,
        _ApiService_,
        _$rootScope_
    ) {
        $httpBackend = _$httpBackend_;
        $controller = _$controller_;
        $compile = _$compile_;
        AuthService = _AuthService_;
        ApiService = _ApiService_;
        $rootScope = _$rootScope_;

        AuthService.logout();
    }));

    afterEach(function () {
        $httpBackend.verifyNoOutstandingExpectation();
        $httpBackend.verifyNoOutstandingRequest();
    });

    it('stores JWT and role after successful login', function () {
        var c = $controller('MainController');

        $httpBackend.expectPOST('/api/auth/login').respond(200, {
            token: 'abc',
            name: 'Teacher T',
            role: 'Teacher',
            email: 't@test.com'
        });

        $httpBackend.expectGET('/api/students').respond(200, []);

        c.credentials = {
            email: 't@test.com',
            password: 'Password1!'
        };

        c.login();
        $httpBackend.flush();

        expect(AuthService.isLoggedIn()).toBeTrue();
        expect(AuthService.isTeacher()).toBeTrue();
    });

    it('shows API failure message on login failure', function () {
        var c = $controller('MainController');

        $httpBackend.expectPOST('/api/auth/login').respond(401, {
            message: 'Invalid email or password.'
        });

        c.login();
        $httpBackend.flush();

        expect(c.message).toBe('Invalid email or password.');
    });

    it('sends bearer token when loading records', function () {
        AuthService.save({
            token: 'jwt-token',
            name: 'Student S',
            role: 'Student',
            email: 's@test.com'
        });

        var result;

        $httpBackend.expectGET('/api/students', function (headers) {
            return headers.Authorization === 'Bearer jwt-token';
        }).respond(200, [
            { recordId: 1, studentName: 'A' }
        ]);

        ApiService.getRecords().then(function (r) {
            result = r.data;
        });

        $httpBackend.flush();

        expect(result.length).toBe(1);
    });

    it('shows teacher controls only for Teacher role', function () {
        AuthService.save({
            token: 's',
            name: 'Student',
            role: 'Student',
            email: 's@test.com'
        });

        expect(AuthService.isTeacher()).toBeFalse();

        AuthService.save({
            token: 't',
            name: 'Teacher',
            role: 'Teacher',
            email: 't@test.com'
        });

        expect(AuthService.isTeacher()).toBeTrue();
    });

    it('shows record loading error', function () {
        AuthService.save({
            token: 'x',
            name: 'Student',
            role: 'Student',
            email: 's@test.com'
        });

        // Set the expected request before creating the controller.
        $httpBackend.expectGET('/api/students').respond(500, {
            message: 'database down'
        });

        // Controller automatically calls load() for logged-in users.
        var c = $controller('MainController');

        $httpBackend.flush();

        expect(c.message).toContain('Could not load records');
    });

});
