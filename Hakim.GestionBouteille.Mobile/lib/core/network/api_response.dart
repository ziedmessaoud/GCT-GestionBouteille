class ApiResponse<T> {
  final bool    success;
  final String  message;
  final T?      data;

  const ApiResponse({
    required this.success,
    required this.message,
    this.data,
  });

  factory ApiResponse.fromJson(
    Map<String, dynamic> json,
    T Function(dynamic)? fromData,
  ) {
    return ApiResponse<T>(
      success: json['success'] as bool? ?? false,
      message: json['message'] as String? ?? '',
      data:    fromData != null && json['data'] != null
                   ? fromData(json['data'])
                   : null,
    );
  }
}
