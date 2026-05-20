class OperationHelper {
  OperationHelper._();

  static String commandToName(int command) {
    return switch (command) {
      1 => 'Remplissage',
      2 => 'Contrôle',
      3 => 'Maintenance',
      4 => 'Rejet',
      5 => 'Transfert',
      _ => 'Inconnu',
    };
  }

  static String commandToNameEn(int command) {
    return switch (command) {
      1 => 'Filling',
      2 => 'Control',
      3 => 'Maintenance',
      4 => 'Rejection',
      5 => 'Transfer',
      _ => 'Unknown',
    };
  }

  static String formatUid(int uid) =>
      uid.toRadixString(16).toUpperCase().padLeft(8, '0');
}
