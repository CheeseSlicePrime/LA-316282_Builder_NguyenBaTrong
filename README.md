# Car Match

**Cách chơi:** chạm vào xe có đèn pha sáng để xe chạy ra ô chờ. Đủ 3 xe cùng màu thì biến mất. Dọn hết xe là thắng, đầy 7 ô là thua.

## 1. Bạn chọn game nào, và vì sao?

Mình chọn Car Match, Traffic Puzzle. Vì luật chơi ngắn và rõ, chạm, xe chạy ra, ghép 3. Vì vậy mình tin có thể làm xong cơ chế chính trong 72 giờ. Game thấy thú vị và có core loop hay và cuốn, với mình cũng nghĩ ra logic game nhanh nên làm luôn.

## 2. Bạn làm được gì, chưa làm được gì?

**Làm được**

- Game Loop chính: xe tự tìm đường ra, tránh tường và xe khác, ghép 3 xe cùng màu, thắng, thua, chơi lại.
- 5 màn chơi. Mỗi màn là một file ScriptableObject, thêm màn 6 không cần sửa code.
- Màu xe ngẫu nhiên, nhưng số xe mỗi màu luôn chia hết cho 3.
- Hộp bí ẩn, và đèn pha cho biết xe nào đi được.
- 4 kỹ năng: hoàn tác, xáo trộn, thêm ô chờ, nam châm (hút xe cùng màu).
- Công cụ trong Inspector: báo xe bị tường chặn kín, báo số xe không chia hết cho 3, và hiện số bước tối thiểu. Khi không dùng kỹ năng, số bước này bằng số xe, vì mỗi lần chạm chỉ đi được 1 xe.

**Chưa làm được**

- Các ô tường cạnh nhau chưa nối liền thành một khối.
- Chưa có đường hầm và cổng chắn như game gốc.
- Chưa có âm thanh và hiệu ứng khi ghép 3.

## 3. Màn 5 khó hơn màn 1 ở chỗ nào? Bạn tăng độ khó bằng cách nào?

| Màn | Số xe | Số màu | Điểm mới |
|:---:|:---:|:---:|---|
| 1 | 9 | 3 | Học cách chạm và ghép |
| 2 | 9 | 3 | Có tường, xe phải đi vòng |
| 3 | 18 | 4 | Bắt đầu có thể thua, nhiều xe hơn |
| 4 | 30 | 4 | Hộp bí ẩn, và nhiều đường vòng hơn |
| 5 | 33 | 5 | Nhiều màu nhất, có tường và nhiều hộp bí ẩn |

- Yếu tố quan trọng nhất là số màu. Khi chưa ghép được, người chơi giữ nhiều nhất 2 xe mỗi màu. Với 3 màu thì tối đa là 6 xe, mà có 7 ô, nên màn 1 và 2 không thể thua.
- Với 5 màu, các ô có thể đầy rất nhanh, nên ở màn 5 người chơi phải tính trước nên lấy xe nào. Nhiều tường hơn làm ít xe ra được cùng lúc hơn, còn hộp bí ẩn giấu màu của xe.

## 4. Nếu có thêm 1 tuần, bạn làm gì trước tiên?

- Mình sẽ làm công cụ vẽ màn dạng lưới ngay trong Inspector trước tiên. Hiện tại mình phải gõ từng hàng chữ như `WCCWCCW`, vừa chậm vừa dễ gõ nhầm.
- Với công cụ mới, mình chỉ cần chọn Xe, Tường, Hộp bí ẩn hoặc Trống rồi bấm vào ô trên lưới. Dữ liệu màn vẫn lưu như cũ, nên code của game và 5 màn hiện có không phải sửa. Nhờ vậy, thêm màn mới sẽ nhanh hơn nhiều.
- Mình cũng sẽ thêm những đường hầm và cổng chắn giống game gốc, thêm kỹ năng mới hoặc chướng ngại vật mới mà khác trong game, ví dụ xe mà lấy 2 chỗ thay vì 1.
