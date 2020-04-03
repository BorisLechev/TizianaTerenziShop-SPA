import { Component, OnInit, Input, Output } from '@angular/core';
import { Review } from 'src/app/components/shared/models/Review';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { ReviewService } from 'src/app/core/services/review/review.service';

@Component({
  selector: 'app-product-reviews',
  templateUrl: './product-reviews.component.html',
  styleUrls: ['./product-reviews.component.scss']
})
export class ProductReviewsComponent implements OnInit {
  @Input() review: Review;

  constructor(
    private authService: AuthenticationService,
    private reviewService: ReviewService
  ) { }

  ngOnInit(): void {
  }

}
