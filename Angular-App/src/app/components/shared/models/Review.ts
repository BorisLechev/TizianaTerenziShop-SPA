export class Review {
    constructor(
    public id: string,
    public reviewText: string,
    public issuerUsername: string,
    public lastModified: Date) {}
}