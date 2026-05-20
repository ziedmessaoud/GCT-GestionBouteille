class MessageMapper {
  MessageMapper._();

  static String map(String key) {
    return _messages[key] ?? key;
  }

  static const Map<String, String> _messages = {
    'AUTH_LOGIN_SUCCESS':        'Connexion réussie',
    'AUTH_CREDENTIALS_REQUIRED': 'Identifiants requis',
    'AUTH_INVALID_CREDENTIALS':  'Identifiant ou mot de passe incorrect',
    'AUTH_ACCOUNT_LOCKED':       'Compte verrouillé. Réessayez dans 10 minutes',
    'AUTH_TOKEN_INVALID':        'Session invalide',
    'AUTH_TOKEN_REFRESHED':      'Session renouvelée',
    'AUTH_TOKEN_EXPIRED':        'Session expirée, veuillez vous reconnecter',
    'AUTH_TOKEN_REUSE_DETECTED': 'Activité suspecte détectée. Toutes les sessions ont été révoquées',
    'AUTH_LOGOUT_SUCCESS':       'Déconnexion réussie',
    'ERROR_INTERNAL':            'Erreur interne du serveur',
    'BOTTLE_NOT_FOUND':          'Bouteille introuvable',
    'USER_NOT_FOUND':            'Utilisateur introuvable',
  };
}
