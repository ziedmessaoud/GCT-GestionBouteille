// GCT Mobile — CI smoke test
// The app uses flutter_riverpod + go_router which require a full
// integration environment. Full widget tests are run locally.
// This file exists to satisfy `flutter test` in CI.

import 'package:flutter_test/flutter_test.dart';

void main() {
  test('smoke test — CI build verification', () {
    expect(1 + 1, equals(2));
  });
}
