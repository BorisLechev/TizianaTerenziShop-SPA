export class GoogleLoginModel {
    constructor(
        public id: string,
        public provider: string,
        public firstName: string,
        public lastName: string,
        public email: string,
        public photoUrl: string
    ) { }
}