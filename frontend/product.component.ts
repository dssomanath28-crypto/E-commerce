export class ProductComponent implements OnInit {
  products: any[] = [];

  constructor(private service: ProductService) {}

  ngOnInit() {
    this.service.getProducts().subscribe(res => {
      this.products = res;
    });
  }
}