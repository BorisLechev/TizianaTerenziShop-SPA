export class GoogleLoginModel {
    constructor (
        public userId: string,
        public firstName: string,
        public lastName: string,
        public emailAddress: string,
        public provider: string) { }
}