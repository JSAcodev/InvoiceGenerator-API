// API Configuration
const API_URL = 'https://localhost:7127/invoice'; // Change this to your API URL

// Load data when page loads
document.addEventListener('DOMContentLoaded', () => {
    loadTemplates();
    loadInvoices();
});

// ==================== TEMPLATES ====================

async function loadTemplates() {
    try {
        const response = await fetch(`${API_URL}/templates`);
        
        if (!response.ok) {
            throw new Error('Error loading templates');
        }
        
        const templates = await response.json();
        displayTemplates(templates);
        populateTemplateSelect(templates);
    } catch (error) {
        console.error('Error:', error);
        showToast('Error loading templates', 'error');
        document.getElementById('templatesBody').innerHTML = `
            <tr><td colspan="4" class="empty-state">Error loading templates</td></tr>
        `;
    }
}

function displayTemplates(templates) {
    const tbody = document.getElementById('templatesBody');
    
    if (!templates || templates.length === 0) {
        tbody.innerHTML = `
            <tr><td colspan="4" class="empty-state">Empty</td></tr>
        `;
        return;
    }
    
    tbody.innerHTML = templates.map(template => `
        <tr>
            <td>${escapeHtml(template.id)}</td>
            <td>${escapeHtml(template.name)}</td>
            <td>${escapeHtml(template.pattern)}</td>
            <td>${template.description ? escapeHtml(template.description) : '<em style="color: #9ca3af;">No description</em>'}</td>
        </tr>
    `).join('');
}

function populateTemplateSelect(templates) {
    const select = document.getElementById('templateSelect');
    
    // Clear previous options except the first one
    select.innerHTML = '<option value="">-- Select a template --</option>';
    
    if (!templates || templates.length === 0) {
        return;
    }
    
    templates.forEach(template => {
        const option = document.createElement('option');
        option.value = template.id;
        option.textContent = template.name;
        select.appendChild(option);
    });
}

function openTemplateModal() {
    document.getElementById('templateModal').classList.add('active');
}

function closeTemplateModal() {
    document.getElementById('templateModal').classList.remove('active');
    document.getElementById('templateForm').reset();
}

// Close modal when clicking outside
window.onclick = function(event) {
    const modal = document.getElementById('templateModal');
    if (event.target === modal) {
        closeTemplateModal();
    }
}

async function createTemplate(event) {
    event.preventDefault();
    
    const name = document.getElementById('templateName').value.trim();
    const pattern = document.getElementById('templatePattern').value.trim();
    const description = document.getElementById('templateDescription').value.trim();
    
    if (pattern.length < 5) {
        showToast('Pattern must be at least 5 characters', 'error');
        return;
    }
    
    const templateData = {
        name: name,
        pattern: pattern,
        description: description || ""
    };
    
    try {
        const response = await fetch(`${API_URL}/newtemplate`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(templateData)
        });
        
        if (!response.ok) {
            const errorData = await response.json();
            console.error('API Error:', errorData);
            
            // Mostrar errores de validación si existen
            if (errorData.errors) {
                const errorMessages = Object.entries(errorData.errors)
                    .map(([field, messages]) => `${field}: ${messages.join(', ')}`)
                    .join('\n');
                throw new Error(errorMessages);
            }
            
            throw new Error(errorData.message || errorData.title || 'Error creating template');
        }
        
        showToast('Template created successfully!', 'success');
        closeTemplateModal();
        
        // Reload templates
        await loadTemplates();
    } catch (error) {
        console.error('Error:', error);
        showToast(error.message || 'Error creating template', 'error');
    }
}

// ==================== INVOICES ====================

async function loadInvoices() {
    try {
        const response = await fetch(`${API_URL}/invoices`);
        
        if (!response.ok) {
            throw new Error('Error loading invoices');
        }
        
        const invoices = await response.json();
        displayInvoices(invoices);
    } catch (error) {
        console.error('Error:', error);
        showToast('Error loading invoices', 'error');
        document.getElementById('invoicesBody').innerHTML = `
            <tr><td colspan="5" class="empty-state">Error loading invoices</td></tr>
        `;
    }
}

function displayInvoices(invoices) {
    const tbody = document.getElementById('invoicesBody');
    
    if (!invoices || invoices.length === 0) {
        tbody.innerHTML = `
            <tr><td colspan="5" class="empty-state">Empty</td></tr>
        `;
        return;
    }

    const sortedInvoices = [...invoices].sort((a, b) => {
        return new Date(b.date) - new Date(a.date);
    });
    
    tbody.innerHTML = sortedInvoices.map(invoice => `
        <tr>
            <td>${escapeHtml(invoice.name)}</td>
            <td><strong>${escapeHtml(invoice.invoiceNumber)}</strong></td>
            <td>${escapeHtml(invoice.nextInvoice)}</td>
            <td>${escapeHtml(invoice.date)}</td>
            <td>${invoice.currentValue}</td>
        </tr>
    `).join('');
}

async function generateInvoice() {
    const templateId = document.getElementById('templateSelect').value;
    
    if (!templateId) {
        showToast('Please select a template', 'error');
        return;
    }
    
    const invoiceData = {
        id: templateId
    };
    
    try {
        const response = await fetch(`${API_URL}/nextinvoice`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(invoiceData)
        });
        
        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.message || 'Error generating invoice');
        }
        
        const newInvoice = await response.json();
        
        showToast('Invoice generated successfully!', 'success');
        
        // Reload invoices
        await loadInvoices();
        
        // Reset select
        document.getElementById('templateSelect').value = '';
    } catch (error) {
        console.error('Error:', error);
        showToast(error.message || 'Error generating invoice', 'error');
    }
}

// ==================== UTILITIES ====================

function showToast(message, type = 'success') {
    const toast = document.getElementById('toast');
    toast.textContent = message;
    toast.className = `toast ${type}`;
    
    // Show toast
    setTimeout(() => toast.classList.add('show'), 100);
    
    // Hide toast after 3 seconds
    setTimeout(() => {
        toast.classList.remove('show');
    }, 3000);
}

function escapeHtml(text) {
    if (text === null || text === undefined) return '';
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.toString().replace(/[&<>"']/g, m => map[m]);
}