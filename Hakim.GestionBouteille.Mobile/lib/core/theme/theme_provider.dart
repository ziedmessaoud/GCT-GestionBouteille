import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

// ── Preference key ─────────────────────────────────────────────────────────

const _kThemeKey = 'theme_mode';

// ── State ──────────────────────────────────────────────────────────────────

class ThemeNotifier extends StateNotifier<ThemeMode> {
  ThemeNotifier() : super(ThemeMode.system) {
    _load();
  }

  Future<void> _load() async {
    final prefs  = await SharedPreferences.getInstance();
    final stored = prefs.getString(_kThemeKey);
    state = switch (stored) {
      'light'  => ThemeMode.light,
      'dark'   => ThemeMode.dark,
      _        => ThemeMode.system,  // 'system' or null → follow device
    };
  }

  Future<void> setMode(ThemeMode mode) async {
    state = mode;
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString(_kThemeKey, switch (mode) {
      ThemeMode.light  => 'light',
      ThemeMode.dark   => 'dark',
      ThemeMode.system => 'system',
    });
  }

  Future<void> toggle(BuildContext context) async {
    // If currently system, resolve to the opposite of current system brightness
    final current = state == ThemeMode.system
        ? MediaQuery.platformBrightnessOf(context)
        : (state == ThemeMode.light ? Brightness.light : Brightness.dark);
    await setMode(
        current == Brightness.light ? ThemeMode.dark : ThemeMode.light);
  }
}

// ── Provider ───────────────────────────────────────────────────────────────

final themeProvider =
    StateNotifierProvider<ThemeNotifier, ThemeMode>((_) => ThemeNotifier());
