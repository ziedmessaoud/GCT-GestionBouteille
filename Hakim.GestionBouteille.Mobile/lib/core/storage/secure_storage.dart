import 'package:flutter_secure_storage/flutter_secure_storage.dart';

/// Wraps flutter_secure_storage with an in-memory fallback.
///
/// flutter_secure_storage throws OperationError on Chrome (dev mode) because
/// the Web Crypto API key derivation fails outside a real HTTPS context.
/// The memory cache keeps the session alive for the current tab while
/// the persistent write is attempted silently in the background.
/// On Android / iOS the secure storage write always succeeds normally.
class SecureStorage {
  SecureStorage._();

  static const _storage = FlutterSecureStorage(
    aOptions: AndroidOptions(encryptedSharedPreferences: true),
    webOptions: WebOptions(
      dbName:    'GctMobileStorage',
      publicKey: 'GctMobileKey2024',
    ),
  );

  static const _keyAccess  = 'access_token';
  static const _keyRefresh = 'refresh_token';

  // In-memory fallback — survives the session even when storage write fails
  static final _cache = <String, String>{};

  // ── Write ──────────────────────────────────────────────────────────────────

  static Future<void> saveTokens({
    required String accessToken,
    required String refreshToken,
  }) async {
    // 1. Memory write always succeeds
    _cache[_keyAccess]  = accessToken;
    _cache[_keyRefresh] = refreshToken;

    // 2. Persistent write — swallow OperationError on web dev mode
    try {
      await Future.wait([
        _storage.write(key: _keyAccess,  value: accessToken),
        _storage.write(key: _keyRefresh, value: refreshToken),
      ]);
    } catch (_) {
      // Storage unavailable (e.g. Chrome dev without HTTPS) — memory cache used
    }
  }

  // ── Read ───────────────────────────────────────────────────────────────────

  static Future<String?> getAccessToken() async {
    if (_cache.containsKey(_keyAccess)) return _cache[_keyAccess];
    try {
      final v = await _storage.read(key: _keyAccess);
      if (v != null) _cache[_keyAccess] = v;
      return v;
    } catch (_) {
      return null;
    }
  }

  static Future<String?> getRefreshToken() async {
    if (_cache.containsKey(_keyRefresh)) return _cache[_keyRefresh];
    try {
      final v = await _storage.read(key: _keyRefresh);
      if (v != null) _cache[_keyRefresh] = v;
      return v;
    } catch (_) {
      return null;
    }
  }

  // ── Clear ──────────────────────────────────────────────────────────────────

  static Future<void> clearTokens() async {
    _cache.remove(_keyAccess);
    _cache.remove(_keyRefresh);
    try {
      await Future.wait([
        _storage.delete(key: _keyAccess),
        _storage.delete(key: _keyRefresh),
      ]);
    } catch (_) {}
  }
}
