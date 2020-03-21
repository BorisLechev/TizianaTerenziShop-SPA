import { Component, OnInit } from '@angular/core';
import * as $ from 'jquery';

@Component({
  selector: 'app-testimonials',
  templateUrl: './testimonials.component.html',
  styleUrls: ['./testimonials.component.scss']
})
export class TestimonialsComponent implements OnInit {

  constructor() { }

  ngOnInit(): void {
    $(document).ready(function() {
      $('img.video-thumb').click(function () {
        
        let id = $(this).attr('data-youtube-id');
        let autoplay = '?autoplay=1';
        let related_no = '&rel=0';
        let src = '//www.youtube.com/embed/' + id + autoplay + related_no;
        
        $("#youtube").attr('src', src);
        return false;
      });

      function toggle_video_modal() {
        $(".js-trigger-modal").on("click", function(event) {
            event.preventDefault();
            $("article").addClass("show-video-modal");
        });
  
        $('article').on('click', '.close-video-modal, .video-modal .overlay', function(event) {
          event.preventDefault();
            
          $("article").removeClass("show-video-modal");
          $("#youtube").attr('src', '');
        });
      }
        
      toggle_video_modal();
    });
  }
}
