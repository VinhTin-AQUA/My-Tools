# AGENT.md

## Công nghệ sử dụng

- Sử dụng thư viện tailwind css v4, mọi cú pháp, cách sử dụng đều phải dùng của phiên bản tailwind css v4
- Angular phiên bản 21, toàn bộ cú pháp, control,... sử dụng đúng phiên bản Angular 21. Ví dụ @for, @if,...

## Code

- Khi tạo ra giao diện phải áp dụng đúng nguyên tắt thiết kế trong file DESIGN.md
- format code tuân thủ theo nguyên tắt trong .editorconfig và .prettierrc
- Chỉ code, không build, không test

## Kiến trúc dự án

- Các component dùng chung như button, input, badge,... được định nghĩa trong thư mục src/app/components
- Servive được tạo trong thư mục src/app/services
- Các trang chức năng được tạo trong src/app/features, các component chỉ dùng trong chức năng nào thì tạo trong thư mục components của feature đó. Tương tự như models chỉ dùng trong feature đó
- Nguyên tắt đặt tên thì phải có hậu tố đằn sau tùy vào chức năng. Ví dụ: .component.ts, .service.ts, .model.ts, .directive, ...Còn riêng các feature chỉ cần đặt đúng tên.
