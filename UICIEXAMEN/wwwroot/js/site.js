// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


// wwwroot/js/site.js (Remplacer le contenu existant)

/**
 * E-Housing - Scripts personnalisés
 * Gestion des interactions client-side
 */

$(document).ready(function () {
    // Initialisation générale
    initializeApp();

    // Gestion des notifications
    initializeNotifications();

    // Gestion des formulaires
    initializeForms();

    // Gestion des tooltips et popovers
    initializeTooltips();

    // Animations d'entrée
    initializeAnimations();
});

/**
 * Initialisation générale de l'application
 */
function initializeApp() {
    // Configuration CSRF pour AJAX
    $.ajaxSetup({
        beforeSend: function (xhr, settings) {
            if (!csrfSafeMethod(settings.type) && !this.crossDomain) {
                xhr.setRequestHeader("X-CSRF-TOKEN", $('input[name="__RequestVerificationToken"]').val());
            }
        }
    });

    // Masquer automatiquement les alertes après 5 secondes
    setTimeout(function () {
        $('.alert').fadeOut();
    }, 5000);

    // NE PAS démarrer le loader global sur les pages d'authentification
    var currentPath = window.location.pathname.toLowerCase();
    var isAuthPage = currentPath.includes('/account/') || currentPath === '/';

    if (!isAuthPage) {
        // Gestion du loader global SEULEMENT si on n'est pas sur une page d'auth
        $(document).ajaxStart(function () {
            showLoader();
        }).ajaxStop(function () {
            hideLoader();
        });
    }
}

/**
 * Vérifier si une méthode HTTP est sûre pour CSRF
 */
function csrfSafeMethod(method) {
    return (/^(GET|HEAD|OPTIONS|TRACE)$/.test(method));
}

/**
 * Gestion des notifications
 */
function initializeNotifications() {
    // Vérifier si on est connecté avant de charger les notifications
    var currentPath = window.location.pathname.toLowerCase();
    var isAuthPage = currentPath.includes('/account/') || currentPath === '/';

    if (!isAuthPage) {
        // Charger les notifications au démarrage SEULEMENT si on est connecté
        loadNotifications();

        // Actualiser les notifications toutes les 30 secondes
        setInterval(loadNotifications, 30000);
    }
}

function loadNotifications() {
    // Vérifier encore une fois avant l'appel AJAX
    var currentPath = window.location.pathname.toLowerCase();
    var isAuthPage = currentPath.includes('/account/') || currentPath === '/';

    if (isAuthPage) {
        return; // Ne pas faire l'appel si on est sur une page d'auth
    }

    $.get('/Home/Notifications')
        .done(function (data) {
            if (data.count > 0) {
                $('#notification-count').text(data.count).show();
                updateNotificationsList(data.notifications);
            } else {
                $('#notification-count').hide();
            }
        })
        .fail(function (xhr) {
            // Gestion d'erreur silencieuse pour les notifications
            if (xhr.status !== 401) {
                console.log('Erreur lors du chargement des notifications');
            }
        });
}

function updateNotificationsList(notifications) {
    var container = $('#notifications-container');
    container.empty();

    if (notifications.length === 0) {
        container.html('<li class="dropdown-item text-muted text-center">Aucune notification</li>');
        return;
    }

    notifications.forEach(function (notification) {
        var icon = getNotificationIcon(notification.type);
        var item = `
            <li>
                <a class="dropdown-item" href="${notification.url || '#'}">
                    <div class="d-flex align-items-start">
                        <div class="me-3">
                            <i class="${icon}"></i>
                        </div>
                        <div class="flex-grow-1">
                            <h6 class="mb-1">${notification.titre}</h6>
                            <p class="mb-1 small">${notification.message}</p>
                            <small class="text-muted">${formatDate(notification.dateCreation)}</small>
                        </div>
                    </div>
                </a>
            </li>
        `;
        container.append(item);
    });
}

function getNotificationIcon(type) {
    if (!type || typeof type !== 'string') {
        return 'fas fa-info-circle text-info';
    }
    
    switch (type.toLowerCase()) {
        case 'success': return 'fas fa-check-circle text-success';
        case 'warning': return 'fas fa-exclamation-triangle text-warning';
        case 'error': return 'fas fa-exclamation-circle text-danger';
        default: return 'fas fa-info-circle text-info';
    }
}

/**
 * Initialisation des formulaires
 */
function initializeForms() {
    // Validation en temps réel
    $('input[data-val], textarea[data-val], select[data-val]').on('blur', function () {
        validateField($(this));
    });

    // Gestion de l'upload de fichiers par glisser-déposer
    initializeFileUpload();

    // Auto-resize des textareas
    $('textarea').each(function () {
        autoResize(this);
    });

    // Formatage automatique des champs monétaires
    $('input[data-type="currency"]').on('input', function () {
        formatCurrency(this);
    });
}

function validateField(field) {
    var value = field.val();
    var isValid = true;
    var errorMessage = '';

    // Validation des champs requis
    if (field.data('val-required') && !value) {
        isValid = false;
        errorMessage = field.data('val-required') || 'Ce champ est requis';
    }

    // Validation email
    if (field.data('val-email') && value && !isValidEmail(value)) {
        isValid = false;
        errorMessage = field.data('val-email') || 'Format d\'email invalide';
    }

    // Validation longueur
    if (field.data('val-length-max') && value.length > field.data('val-length-max')) {
        isValid = false;
        errorMessage = `Maximum ${field.data('val-length-max')} caractères`;
    }

    // Affichage du résultat
    var feedbackElement = field.siblings('.invalid-feedback');
    if (!feedbackElement.length) {
        feedbackElement = $('<div class="invalid-feedback"></div>');
        field.after(feedbackElement);
    }

    if (isValid) {
        field.removeClass('is-invalid').addClass('is-valid');
        feedbackElement.hide();
    } else {
        field.removeClass('is-valid').addClass('is-invalid');
        feedbackElement.text(errorMessage).show();
    }

    return isValid;
}

function isValidEmail(email) {
    var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
}

/**
 * Gestion de l'upload de fichiers
 */
function initializeFileUpload() {
    $('.file-upload-area').on('dragover dragenter', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).addClass('drag-over');
    });

    $('.file-upload-area').on('dragleave dragend', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).removeClass('drag-over');
    });

    $('.file-upload-area').on('drop', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).removeClass('drag-over');

        var files = e.originalEvent.dataTransfer.files;
        handleFileUpload(files);
    });
}

function handleFileUpload(files) {
    if (files.length === 0) return;

    var formData = new FormData();
    for (var i = 0; i < files.length; i++) {
        formData.append('files', files[i]);
    }

    // Afficher la progression
    showUploadProgress();

    $.ajax({
        url: '/Document/Upload',
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        xhr: function () {
            var xhr = new window.XMLHttpRequest();
            xhr.upload.addEventListener("progress", function (evt) {
                if (evt.lengthComputable) {
                    var percentComplete = (evt.loaded / evt.total) * 100;
                    updateUploadProgress(percentComplete);
                }
            }, false);
            return xhr;
        },
        success: function (response) {
            hideUploadProgress();
            showMessage('Fichier(s) uploadé(s) avec succès !', 'success');
            location.reload();
        },
        error: function () {
            hideUploadProgress();
            showMessage('Erreur lors de l\'upload', 'danger');
        }
    });
}

/**
 * Gestion des tooltips et popovers
 */
function initializeTooltips() {
    // Bootstrap tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Bootstrap popovers
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });
}

/**
 * Animations d'entrée
 */
function initializeAnimations() {
    // Observer pour les animations au scroll
    var observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    var observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                entry.target.classList.add('fade-in');
                observer.unobserve(entry.target);
            }
        });
    }, observerOptions);

    // Observer les éléments avec la classe animate-on-scroll
    document.querySelectorAll('.animate-on-scroll').forEach(function (el) {
        observer.observe(el);
    });
}

/**
 * Utilitaires pour les messages
 */
function showMessage(message, type = 'info') {
    var alertClass = `alert-${type}`;
    var iconClass = getAlertIcon(type);

    var alertHtml = `
        <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
            <i class="${iconClass} me-2"></i>
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
        </div>
    `;

    // Insérer en haut de la page
    $('main').prepend(alertHtml);

    // Auto-fermeture après 5 secondes
    setTimeout(function () {
        $('.alert').first().fadeOut();
    }, 5000);
}

function getAlertIcon(type) {
    switch (type) {
        case 'success': return 'fas fa-check-circle';
        case 'danger': return 'fas fa-exclamation-circle';
        case 'warning': return 'fas fa-exclamation-triangle';
        default: return 'fas fa-info-circle';
    }
}

/**
 * Gestion du loader
 */
function showLoader() {
    if (!$('.spinner-overlay').length) {
        $('body').append(`
            <div class="spinner-overlay">
                <div class="spinner-border spinner-border-lg text-primary" role="status">
                <div class="spinner-border spinner-border-lg text-primary" role="status">
                    <span class="visually-hidden">Chargement...</span>
                </div>
            </div>
        `);
    }
    $('.spinner-overlay').show();
}

function hideLoader() {
    $('.spinner-overlay').fadeOut();
}

/**
 * Gestion de la progression d'upload
 */
function showUploadProgress() {
    var progressHtml = `
        <div class="upload-progress-overlay">
            <div class="card">
                <div class="card-body text-center">
                    <h6>Upload en cours...</h6>
                    <div class="progress mb-2">
                        <div class="progress-bar" role="progressbar" style="width: 0%"></div>
                    </div>
                    <small class="text-muted">0%</small>
                </div>
            </div>
        </div>
    `;
    $('body').append(progressHtml);
}

function updateUploadProgress(percent) {
    $('.upload-progress-overlay .progress-bar').css('width', percent + '%');
    $('.upload-progress-overlay .text-muted').text(Math.round(percent) + '%');
}

function hideUploadProgress() {
    $('.upload-progress-overlay').remove();
}

/**
 * Auto-resize des textareas
 */
function autoResize(textarea) {
    textarea.style.height = 'auto';
    textarea.style.height = textarea.scrollHeight + 'px';

    $(textarea).on('input', function () {
        this.style.height = 'auto';
        this.style.height = this.scrollHeight + 'px';
    });
}

/**
 * Formatage des champs monétaires
 */
function formatCurrency(input) {
    var value = input.value.replace(/[^\d.,]/g, '');
    var parts = value.split(',');

    if (parts[0]) {
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ' ');
    }

    input.value = parts.join(',');
}

/**
 * Formatage des dates
 */
function formatDate(dateString) {
    var date = new Date(dateString);
    var now = new Date();
    var diffTime = Math.abs(now - date);
    var diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

    if (diffDays === 0) {
        return 'Aujourd\'hui';
    } else if (diffDays === 1) {
        return 'Hier';
    } else if (diffDays < 7) {
        return `Il y a ${diffDays} jour${diffDays > 1 ? 's' : ''}`;
    } else {
        return date.toLocaleDateString('fr-FR');
    }
}

/**
 * Confirmation d'actions
 */
function confirmAction(message, callback) {
    if (confirm(message)) {
        callback();
    }
}

/**
 * Gestion des modales de confirmation
 */
function showConfirmModal(title, message, confirmCallback, cancelCallback) {
    var modalHtml = `
        <div class="modal fade" id="confirmModal" tabindex="-1" aria-labelledby="confirmModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="confirmModalLabel">${title}</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        ${message}
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Annuler</button>
                        <button type="button" class="btn btn-danger" id="confirmButton">Confirmer</button>
                    </div>
                </div>
            </div>
        </div>
    `;

    // Supprimer toute modale existante
    $('#confirmModal').remove();

    // Ajouter la nouvelle modale
    $('body').append(modalHtml);

    // Gérer les événements
    $('#confirmButton').on('click', function () {
        $('#confirmModal').modal('hide');
        if (confirmCallback) confirmCallback();
    });

    $('#confirmModal').on('hidden.bs.modal', function () {
        $(this).remove();
        if (cancelCallback) cancelCallback();
    });

    // Afficher la modale
    $('#confirmModal').modal('show');
}

/**
 * Recherche en temps réel
 */
function initializeSearch(inputSelector, targetSelector) {
    $(inputSelector).on('keyup', function () {
        var value = $(this).val().toLowerCase();
        $(targetSelector).filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });
}

/**
 * Gestion des onglets avec mémorisation
 */
function initializeTabs() {
    // Sauvegarder l'onglet actif
    $('a[data-bs-toggle="tab"]').on('shown.bs.tab', function (e) {
        localStorage.setItem('activeTab', $(e.target).attr('href'));
    });

    // Restaurer l'onglet actif au chargement
    var activeTab = localStorage.getItem('activeTab');
    if (activeTab) {
        $('a[href="' + activeTab + '"]').tab('show');
    }
}

/**
 * Copie dans le presse-papiers
 */
function copyToClipboard(text) {
    if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(text).then(function () {
            showMessage('Copié dans le presse-papiers !', 'success');
        });
    } else {
        // Fallback pour les navigateurs plus anciens
        var textArea = document.createElement('textarea');
        textArea.value = text;
        document.body.appendChild(textArea);
        textArea.focus();
        textArea.select();
        try {
            document.execCommand('copy');
            showMessage('Copié dans le presse-papiers !', 'success');
        } catch (err) {
            showMessage('Impossible de copier', 'danger');
        }
        document.body.removeChild(textArea);
    }
}

/**
 * Validation de formulaire avancée
 */
function validateForm(formSelector) {
    var isValid = true;
    var form = $(formSelector);

    form.find('input[data-val], textarea[data-val], select[data-val]').each(function () {
        if (!validateField($(this))) {
            isValid = false;
        }
    });

    return isValid;
}

/**
 * Génération de mots de passe
 */
function generatePassword(length = 12) {
    var charset = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_+-=[]{}|;:,.<>?";
    var password = "";

    for (var i = 0, n = charset.length; i < length; ++i) {
        password += charset.charAt(Math.floor(Math.random() * n));
    }

    return password;
}

/**
 * Débounce pour optimiser les appels d'API
 */
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

/**
 * Gestion des erreurs globales AJAX - VERSION CORRIGÉE
 */
$(document).ajaxError(function (event, jqXHR, ajaxSettings, thrownError) {
    console.error('Erreur AJAX:', thrownError);

    // NE PAS rediriger automatiquement si on est déjà sur les pages d'authentification
    var currentPath = window.location.pathname.toLowerCase();
    var isAuthPage = currentPath.includes('/account/login') ||
        currentPath.includes('/account/register') ||
        currentPath === '/';

    if (jqXHR.status === 401 && !isAuthPage) {
        showMessage('Session expirée, redirection vers la page de connexion...', 'warning');
        setTimeout(function () {
            window.location.href = '/Account/Login';
        }, 2000);
    } else if (jqXHR.status === 403) {
        showMessage('Vous n\'avez pas l\'autorisation pour cette action', 'danger');
    } else if (jqXHR.status === 404) {
        showMessage('Ressource introuvable', 'warning');
    } else if (jqXHR.status >= 500) {
        showMessage('Erreur serveur, veuillez réessayer plus tard', 'danger');
    } else if (!isAuthPage) {
        // Seulement afficher l'erreur générique si on n'est pas sur une page d'auth
        showMessage('Une erreur inattendue s\'est produite', 'danger');
    }
});

/**
 * Fonctions spécifiques aux projets
 */
var ProjectManager = {
    updateStatus: function (projectId, status) {
        $.post('/Projet/UpdateStatus', {
            id: projectId,
            status: status
        })
            .done(function (response) {
                if (response.success) {
                    showMessage('Statut mis à jour avec succès !', 'success');
                    location.reload();
                } else {
                    showMessage('Erreur: ' + response.message, 'danger');
                }
            })
            .fail(function () {
                showMessage('Erreur de communication', 'danger');
            });
    },

    deleteProject: function (projectId) {
        showConfirmModal(
            'Supprimer le projet',
            'Êtes-vous sûr de vouloir supprimer ce projet ? Cette action est irréversible.',
            function () {
                $.post('/Projet/Delete/' + projectId)
                    .done(function (response) {
                        if (response.success) {
                            showMessage('Projet supprimé avec succès !', 'success');
                            window.location.href = '/Projet';
                        } else {
                            showMessage('Erreur: ' + response.message, 'danger');
                        }
                    });
            }
        );
    }
};

/**
 * Fonctions spécifiques aux documents
 */
var DocumentManager = {
    delete: function (documentId) {
        showConfirmModal(
            'Supprimer le document',
            'Êtes-vous sûr de vouloir supprimer ce document ?',
            function () {
                $.post('/Document/Delete/' + documentId)
                    .done(function (response) {
                        if (response.success) {
                            showMessage('Document supprimé avec succès !', 'success');
                            location.reload();
                        } else {
                            showMessage('Erreur: ' + response.message, 'danger');
                        }
                    });
            }
        );
    },

    preview: function (documentId) {
        window.open('/Document/Viewer/' + documentId, '_blank');
    }
};

// Export des fonctions pour utilisation globale
window.EHousing = {
    showMessage,
    showLoader,
    hideLoader,
    confirmAction,
    showConfirmModal,
    copyToClipboard,
    validateForm,
    generatePassword,
    ProjectManager,
    DocumentManager
};