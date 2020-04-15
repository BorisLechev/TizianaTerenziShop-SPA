import { Component, Input } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { Review } from 'src/app/components/shared/models/Review';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { ReviewsService } from 'src/app/core/services/reviews/reviews.service';
import { DeleteReviewModalComponent } from '../delete-review-modal/delete-review-modal.component';

@Component({
  selector: 'app-product-reviews',
  templateUrl: './product-reviews.component.html',
  styleUrls: ['./product-reviews.component.scss']
})
export class ProductReviewsComponent {
  @Input() reviews: Review[];
  @Input() productId: string;

  constructor(
    public authService: AuthenticationService,
    private reviewService: ReviewsService,
    private modalService: NgbModal
  ) { }

  deleteReview(reviewId: string) {
    const deleteRef = this.modalService.open(DeleteReviewModalComponent);

    deleteRef.componentInstance.reviewId = reviewId;
    deleteRef.componentInstance.productId = this.productId;
    deleteRef.result
      .then((result) => {
      })
      .catch((error) => {
      });
  }
}
